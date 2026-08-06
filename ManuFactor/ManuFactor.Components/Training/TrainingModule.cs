using ManuFactor.Contracts.Kernel;

namespace ManuFactor.Components.Training;

public sealed class TrainingModule : IComponentModule
{
    public string ComponentName => "Training";

    public IReadOnlyList<NavEntry> NavEntries { get; } =
        [new NavEntry("Training", "/training")];
}
