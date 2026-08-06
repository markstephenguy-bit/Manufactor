using MediatR;
using ManuFactor.Contracts.Storage;

namespace ManuFactor.Adapters.Handlers.Storage;

// Phase 0.4 gives these real bodies: NpgsqlWrapper -> Postgres bytea.

public sealed class StoreDocumentHandler : IRequestHandler<StoreDocumentCommand, StoreDocumentResult>
{
    public Task<StoreDocumentResult> Handle(StoreDocumentCommand request, CancellationToken cancellationToken)
        => throw new NotImplementedException("Phase 0.4 - NpgsqlWrapper/bytea");
}

public sealed class GetDocumentHandler : IRequestHandler<GetDocumentQuery, GetDocumentResult?>
{
    public Task<GetDocumentResult?> Handle(GetDocumentQuery request, CancellationToken cancellationToken)
        => throw new NotImplementedException("Phase 0.4 - NpgsqlWrapper/bytea");
}
