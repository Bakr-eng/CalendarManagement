using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Repositories;

public class CustomerSubmissionRepository(
    CalendarDbContext db)
    : ICustomerSubmissionRepository
{
    public Task<List<CustomerSubmission>> GetByActivityAsync(
        int activityId,
        CancellationToken ct = default)
    {
        return db.CustomerSubmissions
            .AsNoTracking()
            .Where(s => s.ActivityId == activityId)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        CustomerSubmission submission,
        CancellationToken ct = default)
    {
        await db.CustomerSubmissions.AddAsync(
            submission,
            ct);
    }

    public async Task SaveChangesAsync(
        CancellationToken ct = default)
    {
        await db.SaveChangesAsync(ct);
    }
    public Task<CustomerSubmission?> GetByIdAsync(
    int id,
    CancellationToken ct = default)
    {
        return db.CustomerSubmissions
            .FirstOrDefaultAsync(
                s => s.Id == id,
                ct);
    }
}
