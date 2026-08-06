using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.Afal;

public sealed class AfalModule : IComponentModule
{
    public string ComponentName => "AFAL";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("AFAL", "/afal")];
}
