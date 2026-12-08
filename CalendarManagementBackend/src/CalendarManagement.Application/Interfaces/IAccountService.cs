namespace CalendarManagement.Application.Interfaces;

public interface IAccountService
{
    Task<CreateAccountResult> CreateAsync(
        string email, string fullName, string role, string password, CancellationToken ct = default);

    Task<Dictionary<string, AccountInfo>> GetManyAsync(
        IEnumerable<string> appUserIds, CancellationToken ct = default);

    Task<string?> ResetPasswordAsync(string appUserId, CancellationToken ct = default);

    Task DeleteAsync(string appUserId, CancellationToken ct = default);
}

public record AccountInfo(string Email, string Role);

public record CreateAccountResult(string? AppUserId, Dictionary<string, string[]> Errors)
{
    public bool Succeeded => AppUserId is not null;
}
