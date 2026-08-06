namespace ManuFactor.Contracts.Analytics;

/// <summary>
/// Analytics. Drivers: ClickHouse (Lakes) / TimescaleDB (Historian), Superset for BI views (ADR-009). Superset replaces data views only - never reduces any Component's data-collection build (rule 20).
/// </summary>
public interface IAnalyticsPort;
