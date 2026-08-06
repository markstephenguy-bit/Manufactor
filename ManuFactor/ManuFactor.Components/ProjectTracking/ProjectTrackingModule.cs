using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.ProjectTracking;

public sealed class ProjectTrackingModule : IComponentModule
{
    public string ComponentName => "Project Tracking";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Project Tracking", "/project-tracking")];
}
