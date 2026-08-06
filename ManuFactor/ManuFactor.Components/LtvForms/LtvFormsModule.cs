using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.LtvForms;

public sealed class LtvFormsModule : IComponentModule
{
    public string ComponentName => "LTV Forms";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("LTV Forms", "/ltv-forms")];
}
