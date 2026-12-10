using CalendarManagement.Domain.Constants;

namespace CalendarManagement.API;

//   Fallback  – alla endpoints kräver inloggning (IdentityServiceExtensions)
//   Staff     – Admin eller Employee. Läggs på varje endpoint-grupp, så att ett
//               konto utan roll inte kommer åt något.
//   AdminOnly – bara Admin. Grunddata (kunder, platser, personer) och sådant
//               som inte går att ångra (ta bort bilagor).
public static class Policies
{
    public const string Staff = "Staff";
    public const string AdminOnly = "AdminOnly";

    public static readonly string[] StaffRoles = [Roles.Admin, Roles.Employee, Roles.Customer];
}
