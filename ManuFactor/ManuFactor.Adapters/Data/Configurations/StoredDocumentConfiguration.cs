using ManuFactor.Adapters.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManuFactor.Adapters.Data.Configurations;

public sealed class StoredDocumentConfiguration : IEntityTypeConfiguration<StoredDocument>
{
    public void Configure(EntityTypeBuilder<StoredDocument> builder)
    {
        builder.ToTable("documents");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.FileName).IsRequired();
        builder.Property(d => d.ContentType).IsRequired();
        builder.HasOne(d => d.CreatedByProfile)
            .WithMany()
            .HasForeignKey(d => d.CreatedByProfileId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
