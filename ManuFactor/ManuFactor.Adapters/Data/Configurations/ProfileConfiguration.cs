using ManuFactor.Adapters.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManuFactor.Adapters.Data.Configurations;

public sealed class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.ToTable("profiles");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.WindowsUsername).IsRequired();
        builder.HasIndex(p => p.WindowsUsername).IsUnique();
        builder.Property(p => p.Role).HasConversion<string>().IsRequired();
    }
}
