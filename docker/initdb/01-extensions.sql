-- Runs once, automatically, only against a fresh postgres-data volume.
-- Extensions actually in use today; timescaledb-ha bundles many more
-- (postgis, pg_cron, timescaledb, ...) available via CREATE EXTENSION
-- whenever a future need arrives, without an image swap.
CREATE EXTENSION IF NOT EXISTS ltree;    -- Catalog (ADR rev 72, catalog_entities + ltree)
CREATE EXTENSION IF NOT EXISTS vector;   -- Intelligence/Storage.Vectors, primary connection (rev 61)
