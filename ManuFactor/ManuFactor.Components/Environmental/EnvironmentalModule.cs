using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.Environmental;

public sealed class EnvironmentalModule : IComponentModule
{
    public string ComponentName => "Environmental";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Environmental", "/environmental")];
}
