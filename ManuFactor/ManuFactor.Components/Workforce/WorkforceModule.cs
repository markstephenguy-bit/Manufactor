using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.Workforce;

public sealed class WorkforceModule : IComponentModule
{
    public string ComponentName => "Workforce";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Workforce", "/workforce")];
}
