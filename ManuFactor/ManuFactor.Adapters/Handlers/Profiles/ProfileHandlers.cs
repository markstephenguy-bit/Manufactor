using FreeMediator;
using ManuFactor.Adapters.Data.Entities;
using ManuFactor.Adapters.Wrappers.NetworkProtocol;
using ManuFactor.Adapters.Wrappers.RelationalData;
using ManuFactor.Contracts.Profiles;
using Microsoft.EntityFrameworkCore;

namespace ManuFactor.Adapters.Handlers.Profiles;

public sealed class ResolveProfileHandler(ManuFactorDbContext db, DirectoryServicesWrapper directoryServices)
    : IRequestHandler<ResolveProfileCommand, ProfileResult>
{
    public async Task<ProfileResult> Handle(ResolveProfileCommand request, CancellationToken cancellationToken)
    {
        var existing = await db.Profiles.SingleOrDefaultAsync(
            p => p.WindowsUsername == request.WindowsUsername, cancellationToken);

        if (existing is not null)
        {
            return ToResult(existing);
        }

        // First sight (rev 120/121): one-time LDAP enrichment, service-account bind.
        var (displayName, email, department) = directoryServices.TryEnrich(request.WindowsUsername);

        var profile = new Profile
        {
            Id = Guid.NewGuid(),
            WindowsUsername = request.WindowsUsername,
            DisplayName = displayName,
            Email = email,
            Department = department,
            Role = ProfileRole.Guest,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Profiles.Add(profile);
        await db.SaveChangesAsync(cancellationToken);

        return ToResult(profile);
    }

    private static ProfileResult ToResult(Profile profile) => new(
        profile.Id, profile.WindowsUsername, profile.DisplayName, profile.Email, profile.Department, profile.Role);
}
