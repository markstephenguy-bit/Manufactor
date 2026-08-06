namespace ManuFactor.Adapters.Wrappers.RelationalData;

/// <summary>
/// Layer-3 wrapper. Driver (Layer 4): Npgsql + EF Core.
/// Postgres: Data (per-Component tables), Catalog (ltree), Storage (bytea), Analytics/TimescaleDB.
/// Shell only - the driver package installs when its phase makes this real.
/// </summary>
public sealed class NpgsqlWrapper;
