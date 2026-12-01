namespace CalendarManagement.Domain.Constants;

public static class Roles
{
    //  Konstanter så att vi aldrig stavar fel ("admin" vs "Admin").
    public const string Admin = "Admin";       // allt, skapar konton
    public const string Employee = "Employee"; // medarbetare
    public const string Guest = "Guest";       // bara läsa

    public static readonly string[] All = [Admin, Employee, Guest];
}