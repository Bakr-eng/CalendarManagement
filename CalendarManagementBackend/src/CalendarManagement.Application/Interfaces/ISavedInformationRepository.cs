using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Interfaces;

public interface ISavedInformationRepository
{
    Task<List<SavedInformationEntry>> SearchAsync(
        string section,
        string normalizedQuery,
        CancellationToken ct = default);

    Task<SavedInformationEntry?> GetByNameAsync(
        string section,
        string normalizedName,
        CancellationToken ct = default);

    Task AddAsync(
        SavedInformationEntry entry,
        CancellationToken ct = default);

    Task SaveChangesAsync(
        CancellationToken ct = default);
}
