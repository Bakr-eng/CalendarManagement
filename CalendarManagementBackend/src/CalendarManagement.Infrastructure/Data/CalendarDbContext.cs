using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Data;

public class CalendarDbContext(DbContextOptions<CalendarDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<ActivityAttachment> ActivityAttachments => Set<ActivityAttachment>();
    public DbSet<ActivityInformationField> ActivityInformationFields => Set<ActivityInformationField>();
    public DbSet<SavedInformationEntry> SavedInformationEntries => Set<SavedInformationEntry>();
    public DbSet<CustomerSubmission> CustomerSubmissions => Set<CustomerSubmission>();
    public DbSet<ActivityCustomerLink> ActivityCustomerLinks => Set<ActivityCustomerLink>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Hämtar alla IEntityTypeConfiguration-filer automatiskt
        builder.ApplyConfigurationsFromAssembly(typeof(CalendarDbContext).Assembly);
    }
}
