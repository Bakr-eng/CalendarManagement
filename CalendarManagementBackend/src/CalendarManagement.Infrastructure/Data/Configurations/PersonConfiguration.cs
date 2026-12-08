using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalendarManagement.Infrastructure.Data.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> entity)
    {
        entity.HasOne<AppUser>()
            .WithOne()
            .HasForeignKey<Person>(p => p.AppUserId)
            // Tas kontot bort blir personen en gäst igen (aktiviteterna finns kvar)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
