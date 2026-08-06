using ManuFactor.Contracts.Kernel;
using ManuFactor.WebApp.Components;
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
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
                typeof(ManuFactor.Contracts.Kernel.IComponentModule).Assembly,
                typeof(ManuFactor.Adapters.Handlers.Storage.StoreDocumentHandler).Assembly,
                typeof(ManuFactor.Components.LtvForms.LtvFormsModule).Assembly));

            // IComponentModule discovery (ADR rev 52): nav is additive per Component,
            // never a hand-edited central menu.
            var componentsAssembly = typeof(ManuFactor.Components.LtvForms.LtvFormsModule).Assembly;
            foreach (var moduleType in componentsAssembly.GetTypes()
                         .Where(t => t.IsClass && !t.IsAbstract && typeof(IComponentModule).IsAssignableFrom(t)))
            {
                builder.Services.AddSingleton(typeof(IComponentModule), moduleType);
            }

            // Windows Authentication (HC-04) is resolved at the IIS boundary in deployment;
            // Negotiate/Guest-fallback wiring (Phase 0.2) lands when IIS hosting is real -
            // Kestrel-on-dev-box behaves differently, so it is not faked here.

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }
            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
