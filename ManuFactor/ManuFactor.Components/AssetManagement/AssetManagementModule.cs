using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.AssetManagement;

public sealed class AssetManagementModule : IComponentModule
{
    public string ComponentName => "Asset Management";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Asset Management", "/asset-management")];
}
