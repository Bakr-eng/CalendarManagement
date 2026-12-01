namespace CalendarManagement.Domain.Entities;

// En person som kan vara ansvarig för en aktivitet.
// Har inget konto och kan inte logga in
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}