using CalendarManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalendarManagement.Infrastructure.Data.Configurations;

public class ActivityCustomerLinkConfiguration : IEntityTypeConfiguration<ActivityCustomerLink>
{
    public const int TokenLength = 64;

    public void Configure(EntityTypeBuilder<ActivityCustomerLink> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Token)
            .IsRequired()
            .HasMaxLength(TokenLength);

        // Kunden hittar aktiviteten via token -> snabb sökning, och två länkar får aldrig ha samma kod
        builder.HasIndex(l => l.Token).IsUnique();

        // Max en länk per aktivitet
        builder.HasIndex(l => l.ActivityId).IsUnique();

        // Tas aktiviteten bort försvinner länken också
        builder.HasOne<Activity>()
            .WithMany()
            .HasForeignKey(l => l.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
