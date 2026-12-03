using CalendarManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalendarManagement.Infrastructure.Configurations;

public class SavedInformationEntryConfiguration
    : IEntityTypeConfiguration<SavedInformationEntry>
{
    public void Configure(
        EntityTypeBuilder<SavedInformationEntry> builder)
    {
        builder.ToTable("SavedInformationEntries");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Section)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.NormalizedName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.FieldsJson)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.Section,
            x.NormalizedName
        }).IsUnique();
    }
}
