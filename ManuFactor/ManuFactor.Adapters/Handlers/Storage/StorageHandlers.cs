using FreeMediator;
using ManuFactor.Adapters.Data.Entities;
using ManuFactor.Adapters.Wrappers.RelationalData;
using ManuFactor.Contracts.Storage;
using Microsoft.EntityFrameworkCore;

namespace ManuFactor.Adapters.Handlers.Storage;

public sealed class StoreDocumentHandler(ManuFactorDbContext db) : IRequestHandler<StoreDocumentCommand, StoreDocumentResult>
{
    public async Task<StoreDocumentResult> Handle(StoreDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = new StoredDocument
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            FileName = request.FileName,
            ContentType = request.ContentType,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByProfileId = request.CreatedByProfileId
        };

        db.Documents.Add(document);
        await db.SaveChangesAsync(cancellationToken);

        return new StoreDocumentResult(document.Id);
    }
}

public sealed class GetDocumentHandler(ManuFactorDbContext db) : IRequestHandler<GetDocumentQuery, GetDocumentResult?>
{
    public async Task<GetDocumentResult?> Handle(GetDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await db.Documents.SingleOrDefaultAsync(d => d.Id == request.DocumentId, cancellationToken);
        return document is null
            ? null
            : new GetDocumentResult(document.Id, document.Content, document.FileName, document.ContentType);
    }
}
