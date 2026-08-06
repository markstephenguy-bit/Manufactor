using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.Capa;

public sealed class CapaModule : IComponentModule
{
    public string ComponentName => "CAPA";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("CAPA", "/capa")];
}
