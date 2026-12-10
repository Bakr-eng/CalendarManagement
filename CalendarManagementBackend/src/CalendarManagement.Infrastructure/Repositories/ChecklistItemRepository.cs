using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Repositories;

public class ChecklistItemRepository(CalendarDbContext context) : IChecklistItemRepository
{
    public async Task<List<ChecklistItem>> GetByActivityIdAsync(
        int activityId,
        CancellationToken ct = default)
    {
        return await context.ChecklistItems
            .AsNoTracking()
            .Where(x => x.ActivityId == activityId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<ChecklistItem?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.ChecklistItems.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task AddAsync(ChecklistItem item, CancellationToken ct = default)
    {
        await context.ChecklistItems.AddAsync(item, ct);
    }

    public void Remove(ChecklistItem item)
    {
        context.ChecklistItems.Remove(item);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await context.SaveChangesAsync(ct);
    }
}
