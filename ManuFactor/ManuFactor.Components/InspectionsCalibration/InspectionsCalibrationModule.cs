using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.InspectionsCalibration;

public sealed class InspectionsCalibrationModule : IComponentModule
{
    public string ComponentName => "Inspections & Calibration";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Inspections & Calibration", "/inspections-calibration")];
}
