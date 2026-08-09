namespace ManuFactor.Adapters.Data.Entities;

// Storage port (Postgres bytea, ADR rev 46/56). Named StoredDocument, not
// Document, to avoid ambiguity with unrelated framework types.
public sealed class StoredDocument
{
    public Guid Id { get; set; }
    public required byte[] Content { get; set; }
    public required string FileName { get; set; }
    public required string ContentType { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Guid? CreatedByProfileId { get; set; }
    public Profile? CreatedByProfile { get; set; }
}
