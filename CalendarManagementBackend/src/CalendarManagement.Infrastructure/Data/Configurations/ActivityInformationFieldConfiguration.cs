using CalendarManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalendarManagement.Infrastructure.Data.Configurations;

public class ActivityInformationFieldConfiguration
    : IEntityTypeConfiguration<ActivityInformationField>
{
    public void Configure(
        EntityTypeBuilder<ActivityInformationField> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Section)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(f => f.FieldKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.Value)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.HasIndex(f => new
        {
            f.ActivityId,
            f.Section,
            f.FieldKey
        }).IsUnique();

        builder.HasOne(f => f.Activity)
            .WithMany()
            .HasForeignKey(f => f.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
