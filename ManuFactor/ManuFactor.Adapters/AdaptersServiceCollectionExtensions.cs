using FluentValidation;
using ManuFactor.Adapters.Pipeline;
using ManuFactor.Adapters.Validators;
using ManuFactor.Adapters.Wrappers.InProcessEngine;
using ManuFactor.Adapters.Wrappers.NetworkProtocol;
using ManuFactor.Adapters.Wrappers.RelationalData;
using FreeMediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ManuFactor.Adapters;

public static class AdaptersServiceCollectionExtensions
{
    // Deployables call this instead of referencing FluentValidation, EF Core,
    // or the pipeline behaviors directly - WebApp is binding-only (fitness
    // test: WebApp_is_binding_only) and must never see ManuFactor.Adapters.Wrappers.
    public static IServiceCollection AddManuFactorAdapters(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssemblyContaining<StoreDocumentCommandValidator>();

        // MediatR pipeline behaviors (Phase 0.3, M2): Logging outermost so it
        // captures validation short-circuits too; Validation closest to the handler.
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationWrapper<,>));

        // Data (Phase 0.4, M3): single normalized schema (rev 110), one DbContext.
        services.AddDbContext<ManuFactorDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Manufactor")));

        // Identity.Directory (rev 119/120): LDAP enrichment only, service-account bind.
        services.Configure<LdapOptions>(configuration.GetSection("Ldap"));
        services.AddScoped<DirectoryServicesWrapper>();

        return services;
    }

    // Dev-only auto-migrate (DEV-PLAN M3: "startup Database.Migrate()" chosen
    // over manual dotnet ef database update - no deployment pipeline exists
    // yet; reconsider at publish time). WebApp calls this, never touching
    // ManuFactorDbContext by name.
    public static void ApplyManuFactorMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ManuFactorDbContext>().Database.Migrate();
    }
}
