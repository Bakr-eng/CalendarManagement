using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Repositories;

public class InformationFieldRepository(CalendarDbContext db)
    : IInformationFieldRepository
{
    public Task<List<ActivityInformationField>> GetBySectionAsync(
        int activityId,
        string section,
        CancellationToken ct = default)
    {
        return db.ActivityInformationFields
            .AsNoTracking()
            .Where(f =>
                f.ActivityId == activityId &&
                f.Section == section)
            .ToListAsync(ct);
    }
    public Task<ActivityInformationField?> GetByKeyAsync(
        int activityId,
        string section,
        string fieldKey,
        CancellationToken ct = default)
    {
        return db.ActivityInformationFields
            .FirstOrDefaultAsync(f =>
                f.ActivityId == activityId &&
                f.Section == section &&
                f.FieldKey == fieldKey, ct);
    }
    public async Task AddAsync(
        ActivityInformationField field,
        CancellationToken ct = default)
    {
        await db.ActivityInformationFields.AddAsync(field, ct);
    }
    public async Task SaveChangesAsync(
        CancellationToken ct = default)
    {
        await db.SaveChangesAsync(ct);
    }
    public async Task<List<ActivityInformationField>> GetByActivityAsync(
    int activityId,
    CancellationToken ct = default)
    {
        return await db.Set<ActivityInformationField>()
            .AsNoTracking()
            .Where(field => field.ActivityId == activityId)
            .ToListAsync(ct);
    }
}
