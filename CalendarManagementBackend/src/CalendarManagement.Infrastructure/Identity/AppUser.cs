using Microsoft.AspNetCore.Identity;

namespace CalendarManagement.Infrastructure.Identity;

public class AppUser : IdentityUser
{
    public const int FullNameMaxLength = 200;

    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
