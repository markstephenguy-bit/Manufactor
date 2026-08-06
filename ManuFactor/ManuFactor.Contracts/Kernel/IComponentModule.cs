namespace ManuFactor.Contracts.Kernel;

/// <summary>
/// The additive nav-registration seam (ADR rev 52): each Component declares its own
/// navigation entries; the WebApp discovers every implementation at startup.
/// Adding a Component never means editing a shared menu file.
/// </summary>
public interface IComponentModule
{
    string ComponentName { get; }
    IReadOnlyList<NavEntry> NavEntries { get; }
}

public sealed record NavEntry(string Label, string Href);
