using FreeMediator;

namespace ManuFactor.Contracts.Data;

// Deliberately throwaway (DEV-PLAN M3: "minimal proof table + Command/Query
// pair") - exists only to prove the Data root is callable end-to-end via
// FreeMediator with identity flowing through from M1/M3's Profile resolution.
// Not a real feature; real Data shapes arrive per-Component starting M5.

public sealed record CreateDataProofNoteCommand(string Note, Guid? CreatedByProfileId) : IRequest<Guid>;

public sealed record ListDataProofNotesQuery : IRequest<IReadOnlyList<DataProofNoteResult>>;

public sealed record DataProofNoteResult(Guid Id, string Note, DateTime CreatedAtUtc, Guid? CreatedByProfileId);
