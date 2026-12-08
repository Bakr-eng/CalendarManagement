using CalendarManagement.Domain.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CalendarManagement.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider services, string? adminEmail, string? adminPassword, string? adminFullName)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        // ----------  Rolles ----------
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                ThrowIfFailed(roleResult, $"Kunde inte skapa rollen {role}");
            }
        }

        // ---------- admin ----------
        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        if (await userManager.FindByEmailAsync(adminEmail) is not null)
        {
            return;
        }

        var admin = new AppUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FullName = string.IsNullOrWhiteSpace(adminFullName) ? "Admin" : adminFullName,
            CreatedAt = DateTime.UtcNow
        };

        // CreateAsync hashar lösenordet och kontrollerar lösenordsreglerna
        var createResult = await userManager.CreateAsync(admin, adminPassword);
        ThrowIfFailed(createResult, "Kunde inte skapa admin-kontot");

        var addRoleResult = await userManager.AddToRoleAsync(admin, Roles.Admin);
        ThrowIfFailed(addRoleResult, "Kunde inte ge admin-kontot rollen Admin");
    }

    private static void ThrowIfFailed(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"{message}: {errors}");
        }
    }
}
