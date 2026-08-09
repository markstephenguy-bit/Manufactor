using FreeMediator;
using ManuFactor.Adapters.Data.Entities;
using ManuFactor.Adapters.Wrappers.RelationalData;
using ManuFactor.Contracts.Data;
using Microsoft.EntityFrameworkCore;

namespace ManuFactor.Adapters.Handlers.Data;

public sealed class CreateDataProofNoteHandler(ManuFactorDbContext db) : IRequestHandler<CreateDataProofNoteCommand, Guid>
{
    public async Task<Guid> Handle(CreateDataProofNoteCommand request, CancellationToken cancellationToken)
    {
        var note = new DataProofNote
        {
            Id = Guid.NewGuid(),
            Note = request.Note,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByProfileId = request.CreatedByProfileId
        };

        db.DataProofNotes.Add(note);
        await db.SaveChangesAsync(cancellationToken);

        return note.Id;
    }
}

public sealed class ListDataProofNotesQueryHandler(ManuFactorDbContext db)
    : IRequestHandler<ListDataProofNotesQuery, IReadOnlyList<DataProofNoteResult>>
{
    public async Task<IReadOnlyList<DataProofNoteResult>> Handle(ListDataProofNotesQuery request, CancellationToken cancellationToken)
        => await db.DataProofNotes
            .Select(n => new DataProofNoteResult(n.Id, n.Note, n.CreatedAtUtc, n.CreatedByProfileId))
            .ToListAsync(cancellationToken);
}
