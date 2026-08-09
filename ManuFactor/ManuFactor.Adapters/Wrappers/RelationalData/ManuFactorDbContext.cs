using ManuFactor.Adapters.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ManuFactor.Adapters.Wrappers.RelationalData;

/// <summary>
/// Layer-3 wrapper. Driver (Layer 4): Npgsql + EF Core. This DbContext IS the
/// wrapper (the "NpgsqlWrapper" named in the Wrappers tab) - EF Core's own
/// pattern already provides the driver-isolation a separate class would only
/// duplicate. One database, one normalized schema (rev 110) - no schema-per-
/// Component, no schema-per-Port. Serves Data, Storage, and (later) Catalog/
/// Analytics-Historian from this same instance.
/// </summary>
public sealed class ManuFactorDbContext(DbContextOptions<ManuFactorDbContext> options) : DbContext(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<StoredDocument> Documents => Set<StoredDocument>();
    public DbSet<DataProofNote> DataProofNotes => Set<DataProofNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ManuFactorDbContext).Assembly);
    }
}
