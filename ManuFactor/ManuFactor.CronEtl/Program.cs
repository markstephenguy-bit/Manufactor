using ManuFactor.Adapters;
using FreeMediator;

namespace ManuFactor.CronEtl;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        // Runs as a Windows Service under SCM when installed (sc create);
        // no-ops when running from the console/debugger on the dev box.
        builder.Services.AddWindowsService();

        // MediatR: same in-process dispatch seam as the WebApp (ADR rev 49).
        builder.Services.AddMediator(cfg => cfg.RegisterServicesFromAssemblies(
            typeof(ManuFactor.Contracts.Kernel.IComponentModule).Assembly,
            typeof(ManuFactor.Adapters.Handlers.Storage.StoreDocumentHandler).Assembly,
            typeof(ManuFactor.Components.LtvForms.LtvFormsModule).Assembly));
        // Pipeline behaviors (validation, logging - Phase 0.3, M2) register here.
        builder.Services.AddManuFactorAdapters(builder.Configuration);
        builder.Services.AddHostedService<Worker>();

        var host = builder.Build();
        host.Run();
    }
}
