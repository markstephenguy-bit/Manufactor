using ManuFactor.Contracts.Profiles;

namespace ManuFactor.Adapters.Data.Entities;

public sealed class Profile
{
    public Guid Id { get; set; }
    public required string WindowsUsername { get; set; }
    public string? DisplayName { get; set; }
    public string? Email { get; set; }
    public string? Department { get; set; }
    public ProfileRole Role { get; set; } = ProfileRole.Guest;
    public DateTime CreatedAtUtc { get; set; }
}
