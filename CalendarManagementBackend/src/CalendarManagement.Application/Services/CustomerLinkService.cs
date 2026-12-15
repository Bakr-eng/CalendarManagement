using System.Security.Cryptography;
using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

// TimeProvider = "klockan". I tester kan vi byta den och låtsas att 8 dagar har gått.
public class CustomerLinkService(ICustomerLinkRepository repository, TimeProvider time) : ICustomerLinkService
{
    public static readonly TimeSpan ValidFor = TimeSpan.FromDays(7);

    public async Task<CustomerLinkDto?> GetAsync(int activityId, CancellationToken ct = default)
    {
        var link = await repository.GetByActivityIdAsync(activityId, ct);

        // Ingen länk, eller så har den gått ut
        if (link is null || link.ExpiresAtUtc <= Now())
        {
            return null;
        }

        return ToDto(link);
    }

    public async Task<CustomerLinkDto?> CreateAsync(int activityId, CancellationToken ct = default)
    {
        if (!await repository.ActivityExistsAsync(activityId, ct))
        {
            return null; // 404
        }

        var now = Now();
        var link = new ActivityCustomerLink
        {
            ActivityId = activityId,
            Token = GenerateToken(),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.Add(ValidFor)
        };

        // En ny länk ersätter den gamla – den gamla slutar fungera
        await repository.ReplaceAsync(link, ct);

        return ToDto(link);
    }

    public Task<bool> DeleteAsync(int activityId, CancellationToken ct = default) =>
        repository.DeleteByActivityIdAsync(activityId, ct);

    // 32 slumpade byte = 64 tecken (0-9, A-F). Omöjligt att gissa.
    // RandomNumberGenerator är säker slump (inte Random, som går att förutsäga).
    private static string GenerateToken() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private DateTime Now() => time.GetUtcNow().UtcDateTime;

    private static CustomerLinkDto ToDto(ActivityCustomerLink link) =>
        new(link.Token, link.ExpiresAtUtc);
}
