namespace CalendarManagement.Domain.Constants;

public static class Roles
{
    public const string Admin = "Admin";       
    public const string Employee = "Employee"; 
    public const string Guest = "Guest";       

    public static readonly string[] All = [Admin, Employee, Guest];
}