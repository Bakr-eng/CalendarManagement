using CalendarManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalendarManagement.Infrastructure.Data.Configurations;

public class ChecklistItemConfiguration : IEntityTypeConfiguration<ChecklistItem>
{
    public void Configure(EntityTypeBuilder<ChecklistItem> entity)
    {
        // nvarchar(max) -> nvarchar(50) / nvarchar(500) i domain
        entity.Property(x => x.Section)
            .IsRequired() 
            .HasMaxLength(ChecklistItem.SectionMaxLength);

        entity.Property(x => x.Text)
            .IsRequired()
            .HasMaxLength(ChecklistItem.TextMaxLength);

        // Snabbare GET /api/checklists/activity/{activityId}
        entity.HasIndex(x => x.ActivityId);
    }
}
