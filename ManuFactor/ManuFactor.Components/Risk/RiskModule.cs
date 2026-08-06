using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.Risk;

public sealed class RiskModule : IComponentModule
{
    public string ComponentName => "Risk";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Risk", "/risk")];
}
