namespace ManuFactor.Adapters.Wrappers.RelationalData;

/// <summary>
/// Layer-3 wrapper. Driver (Layer 4): ClickHouse.Client + Dapper.
/// Analytics Data Lakes (ADR-009).
/// Shell only - the driver package installs when its phase makes this real.
/// </summary>
public sealed class ClickHouseWrapper;
