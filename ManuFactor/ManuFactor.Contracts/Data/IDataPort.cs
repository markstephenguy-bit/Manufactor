namespace ManuFactor.Contracts.Data;

/// <summary>
/// Data (root 1). Driver: Postgres, single normalized schema via NpgsqlWrapper (rev 110 - not per-Component tables). Real Command/Query shapes land at Phase 0.4/Phase A build time.
/// </summary>
public interface IDataPort;
