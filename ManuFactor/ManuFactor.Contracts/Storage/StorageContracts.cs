using FreeMediator;

namespace ManuFactor.Contracts.Storage;

// Port: Storage (taxonomy root 5). Driver: Postgres bytea (ADR rev 46/56).
// Exists so a composed document can be reviewed/edited between creation and
// printing (rev 46) - storage is its own concern, never an implicit side effect.

public sealed record StoreDocumentCommand(byte[] Content, string FileName, string ContentType, Guid? CreatedByProfileId = null)
    : IRequest<StoreDocumentResult>;

public sealed record StoreDocumentResult(Guid DocumentId);

public sealed record GetDocumentQuery(Guid DocumentId) : IRequest<GetDocumentResult?>;

public sealed record GetDocumentResult(Guid DocumentId, byte[] Content, string FileName, string ContentType);
