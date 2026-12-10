using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Interfaces;

public interface IChecklistItemRepository
{
    Task<List<ChecklistItem>> GetByActivityIdAsync(int activityId, CancellationToken ct = default);

    // Spårad av EF Core, så att ändringar sparas med SaveChangesAsync
    Task<ChecklistItem?> GetByIdAsync(int id, CancellationToken ct = default);

    Task AddAsync(ChecklistItem item, CancellationToken ct = default);

    void Remove(ChecklistItem item);

    Task SaveChangesAsync(CancellationToken ct = default);
}
