using System.Security.Cryptography;
using CalendarManagement.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Identity;

// Implementerar IAccountService (från Application) med ASP.NET Core Identity.
public class AccountService(UserManager<AppUser> userManager) : IAccountService
{
    public async Task<CreateAccountResult> CreateAsync(
        string email, string fullName, string role, string password, CancellationToken ct = default)
    {
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            CreatedAt = DateTime.UtcNow
        };

        // Hashar lösenordet
        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return new CreateAccountResult(null, ToErrors(createResult));
        }

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            // Ett konto utan roll ska inte finnas kvar
            await userManager.DeleteAsync(user);
            return new CreateAccountResult(null, ToErrors(roleResult));
        }

        return new CreateAccountResult(user.Id, new Dictionary<string, string[]>());
    }

    public async Task<Dictionary<string, AccountInfo>> GetManyAsync(
        IEnumerable<string> appUserIds, CancellationToken ct = default)
    {
        var ids = appUserIds.Distinct().ToList();
        var result = new Dictionary<string, AccountInfo>();

        if (ids.Count == 0)
        {
            return result;
        }

        // Alla konton i EN fråga
        var users = await userManager.Users
            .Where(u => ids.Contains(u.Id))
            .ToListAsync(ct);

        
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            result[user.Id] = new AccountInfo(user.Email ?? "", roles.FirstOrDefault() ?? "");
        }

        return result;
    }

    public async Task<string?> ResetPasswordAsync(string appUserId, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(appUserId);
        if (user is null)
        {
            return null;
        }

        var newPassword = GeneratePassword();

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, newPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Kunde inte återställa lösenordet: {errors}");
        }

        // Var kontot låst efter för många försök? Lås upp det.
        await userManager.SetLockoutEndDateAsync(user, null);
        await userManager.ResetAccessFailedCountAsync(user);

        return newPassword;
    }

    public async Task DeleteAsync(string appUserId, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(appUserId);
        if (user is not null)
        {
            await userManager.DeleteAsync(user);
        }
    }

    // Slumpar ett lösenord som alltid följer reglerna: 14 tecken med
    // minst en stor bokstav, en liten bokstav, en siffra och ett specialtecken.
    private static string GeneratePassword()
    {
        const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lower = "abcdefghijklmnopqrstuvwxyz";
        const string digits = "0123456789";
        const string symbols = "!#%&*?";
        const string all = upper + lower + digits + symbols;

        var chars = new List<char>
        {
            upper[RandomNumberGenerator.GetInt32(upper.Length)],
            lower[RandomNumberGenerator.GetInt32(lower.Length)],
            digits[RandomNumberGenerator.GetInt32(digits.Length)],
            symbols[RandomNumberGenerator.GetInt32(symbols.Length)]
        };

        while (chars.Count < 14)
        {
            chars.Add(all[RandomNumberGenerator.GetInt32(all.Length)]);
        }

        // Blanda ordningen, så att den stora bokstaven inte alltid är först
        var array = chars.ToArray();
        RandomNumberGenerator.Shuffle<char>(array);
        return new string(array);
    }

    private static Dictionary<string, string[]> ToErrors(IdentityResult result)
    {
        return result.Errors
            .Select(Translate)
            .GroupBy(error => error.Field)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Message).Distinct().ToArray());
    }

    private static (string Field, string Message) Translate(IdentityError error) => error.Code switch
    {
        "DuplicateEmail" or "DuplicateUserName" =>
            ("email", "E-posten används redan av ett annat konto."),
        "InvalidEmail" or "InvalidUserName" =>
            ("email", "Ogiltig e-postadress."),
        "PasswordTooShort" =>
            ("password", "Lösenordet måste vara minst 10 tecken."),
        "PasswordRequiresDigit" =>
            ("password", "Lösenordet måste innehålla en siffra."),
        "PasswordRequiresLower" =>
            ("password", "Lösenordet måste innehålla en liten bokstav."),
        "PasswordRequiresUpper" =>
            ("password", "Lösenordet måste innehålla en stor bokstav."),
        "PasswordRequiresNonAlphanumeric" =>
            ("password", "Lösenordet måste innehålla ett specialtecken, t.ex. ! eller #."),
        _ => ("account", error.Description)
    };
}