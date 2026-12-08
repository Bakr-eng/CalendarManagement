namespace CalendarManagement.Domain.Entities;

// En person som kan vara ansvarig för en aktivitet.
// Gäst = inget konto. Personal = har ett konto och kan logga in.
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? AppUserId { get; set; }

    // Om det är anställd, kan sparas i AppUserId
    public bool IsStaff => AppUserId is not null;
}
