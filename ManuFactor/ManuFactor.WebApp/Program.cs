using ManuFactor.Adapters;
using ManuFactor.Contracts.Kernel;
using FreeMediator;
using ManuFactor.WebApp.Components;
using ManuFactor.WebApp.Identity;
using Microsoft.AspNetCore.Authentication.Negotiate;
using MudBlazor.Services;

namespace ManuFactor.WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add MudBlazor services
            builder.Services.AddMudServices();

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // MediatR: the system-wide in-process Command/Query dispatch seam (ADR rev 49).
            // Handlers live in Adapters (Port side) and Components (Component side).
            builder.Services.AddMediator(cfg => cfg.RegisterServicesFromAssemblies(
                typeof(ManuFactor.Contracts.Kernel.IComponentModule).Assembly,
                typeof(ManuFactor.Adapters.Handlers.Storage.StoreDocumentHandler).Assembly,
                typeof(ManuFactor.Components.LtvForms.LtvFormsModule).Assembly));
            // Pipeline behaviors (validation, logging - Phase 0.3, M2) and validator
            // scanning register here, not with named Wrapper/behavior types in this
            // file - WebApp is binding-only and must never see ManuFactor.Adapters.Wrappers.
            builder.Services.AddManuFactorAdapters(builder.Configuration);

            // IComponentModule discovery (ADR rev 52): nav is additive per Component,
            // never a hand-edited central menu.
            var componentsAssembly = typeof(ManuFactor.Components.LtvForms.LtvFormsModule).Assembly;
            foreach (var moduleType in componentsAssembly.GetTypes()
                         .Where(t => t.IsClass && !t.IsAbstract && typeof(IComponentModule).IsAssignableFrom(t)))
            {
                builder.Services.AddSingleton(typeof(IComponentModule), moduleType);
            }

            // Windows Authentication (HC-04): Negotiate resolves the caller on Kestrel
            // on this domain-joined dev box; IIS hosting at EC2 publish time reuses the
            // same scheme. UseAuthentication() must still run the pipeline (Negotiate's
            // handler requires it - AuthenticateAsync throws otherwise); GuestFallback-
            // Middleware (below) then re-authenticates explicitly and substitutes Guest
            // when it can't resolve an identity, per ADR-003.
            builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
                .AddNegotiate();

            var app = builder.Build();

            // Dev-only auto-migrate (M3) - reconsider at publish time.
            app.Services.ApplyManuFactorMigrations();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }
            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

            app.UseAuthentication();
            app.UseGuestFallback();
            app.UseProfileResolution();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
