namespace ManuFactor.Adapters.Data.Entities;

// Deliberately throwaway (see Contracts/Data/DataProofContracts.cs).
public sealed class DataProofNote
{
    public Guid Id { get; set; }
    public required string Note { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Guid? CreatedByProfileId { get; set; }
    public Profile? CreatedByProfile { get; set; }
}
