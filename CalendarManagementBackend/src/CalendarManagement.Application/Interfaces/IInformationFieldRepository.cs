using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Interfaces;

public interface IInformationFieldRepository
{
    Task<List<ActivityInformationField>> GetBySectionAsync(
        int activityId,
        string section,
        CancellationToken ct = default);
    Task<List<ActivityInformationField>> GetByActivityAsync(
    int activityId,
    CancellationToken ct = default);

    Task<ActivityInformationField?> GetByKeyAsync(
        int activityId,
        string section,
        string fieldKey,
        CancellationToken ct = default);

    Task AddAsync(
        ActivityInformationField field,
        CancellationToken ct = default);

    Task SaveChangesAsync(
        CancellationToken ct = default);
}

