using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Repositories;

public class CustomerLinkRepository(CalendarDbContext db) : ICustomerLinkRepository
{
    public Task<bool> ActivityExistsAsync(int activityId, CancellationToken ct = default) =>
        db.Activities.AnyAsync(a => a.Id == activityId, ct);

    public Task<ActivityCustomerLink?> GetByActivityIdAsync(int activityId, CancellationToken ct = default) =>
        db.ActivityCustomerLinks
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.ActivityId == activityId, ct);

    // NY: kunden hittar sin aktivitet via token (unikt index -> snabbt)
    public Task<ActivityCustomerLink?> GetByTokenAsync(string token, CancellationToken ct = default) =>
        db.ActivityCustomerLinks
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Token == token, ct);

    public async Task ReplaceAsync(ActivityCustomerLink link, CancellationToken ct = default)
    {
        // Båda stegen eller inget
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        await db.ActivityCustomerLinks
            .Where(l => l.ActivityId == link.ActivityId)
            .ExecuteDeleteAsync(ct);

        db.ActivityCustomerLinks.Add(link);
        await db.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
    }

    public async Task<bool> DeleteByActivityIdAsync(int activityId, CancellationToken ct = default)
    {
        var deletedRows = await db.ActivityCustomerLinks
            .Where(l => l.ActivityId == activityId)
            .ExecuteDeleteAsync(ct);

        return deletedRows > 0;
    }
}
