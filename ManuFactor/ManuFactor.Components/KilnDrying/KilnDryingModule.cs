using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.KilnDrying;

public sealed class KilnDryingModule : IComponentModule
{
    public string ComponentName => "Kiln Drying";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Kiln Drying", "/kiln-drying")];
}
