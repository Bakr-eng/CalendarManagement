using CalendarManagement.Application.DTOs;

namespace CalendarManagement.Application.Interfaces;

public interface IActivityService
{
    Task<List<ActivityDto>> GetAllAsync(
        ActivityFilter filter,
        CancellationToken ct = default);

    Task<ActivityDto?> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<ActivityDto> CreateAsync(
        CreateActivityRequest request,
        CancellationToken ct = default);
    Task<ActivityDto?> UpdateAsync(
    int id,
    CreateActivityRequest request,
    CancellationToken ct = default);
    Task<bool> DeleteAsync(
    int id,
    CancellationToken ct = default);
}
