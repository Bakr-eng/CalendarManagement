using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Repositories;

public class SavedInformationRepository(CalendarDbContext db)
    : ISavedInformationRepository
{
    public Task<List<SavedInformationEntry>> SearchAsync(
        string section,
        string normalizedQuery,
        CancellationToken ct = default)
    {
        return db.SavedInformationEntries
            .AsNoTracking()
            .Where(x =>
                x.Section == section &&
                (normalizedQuery == "" ||
                 x.NormalizedName.Contains(normalizedQuery)))
            .OrderBy(x => x.Name)
            .Take(10)
            .ToListAsync(ct);
    }
    public Task<SavedInformationEntry?> GetByNameAsync(
        string section,
        string normalizedName,
        CancellationToken ct = default)
    {
        return db.SavedInformationEntries
            .FirstOrDefaultAsync(x =>
                x.Section == section &&
                x.NormalizedName == normalizedName, ct);
    }
    public async Task AddAsync(
        SavedInformationEntry entry,
        CancellationToken ct = default)
    {
        await db.SavedInformationEntries.AddAsync(entry, ct);
    }
    public async Task SaveChangesAsync(
        CancellationToken ct = default)
    {
        await db.SaveChangesAsync(ct);
    }
}
