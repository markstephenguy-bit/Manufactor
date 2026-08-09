using ManuFactor.Adapters.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManuFactor.Adapters.Data.Configurations;

public sealed class DataProofNoteConfiguration : IEntityTypeConfiguration<DataProofNote>
{
    public void Configure(EntityTypeBuilder<DataProofNote> builder)
    {
        builder.ToTable("data_port_proof");
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Note).IsRequired();
        builder.HasOne(n => n.CreatedByProfile)
            .WithMany()
            .HasForeignKey(n => n.CreatedByProfileId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
