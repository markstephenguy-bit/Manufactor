using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.ParameterProcessChange;

public sealed class ParameterProcessChangeModule : IComponentModule
{
    public string ComponentName => "Parameter/Process Change";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Parameter/Process Change", "/parameter-process-change")];
}
