using FreeMediator;

namespace ManuFactor.Contracts.Profiles;

// A Windows-recognized identity's record in ManuFactor - first persisted here
// (build_order M3). Never created for Guest (session 026 trust model): only
// a real, recognized Windows identity gets a row.

public enum ProfileRole
{
    Guest,
    NormalUser,
    PowerUser,
    Admin
}

// Look up (or create, on first sight) the Profile for a recognized Windows
// username. Creation triggers one-time LDAP enrichment (Identity.Directory) -
// never repeated for the same person afterward.
public sealed record ResolveProfileCommand(string WindowsUsername) : IRequest<ProfileResult>;

public sealed record ProfileResult(
    Guid ProfileId,
    string WindowsUsername,
    string? DisplayName,
    string? Email,
    string? Department,
    ProfileRole Role);
