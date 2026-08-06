using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.OperationalReporting;

public sealed class OperationalReportingModule : IComponentModule
{
    public string ComponentName => "Operational Reporting";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Operational Reporting", "/operational-reporting")];
}
