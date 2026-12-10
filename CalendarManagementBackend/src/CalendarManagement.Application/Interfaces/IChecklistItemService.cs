using CalendarManagement.Application.DTOs;

namespace CalendarManagement.Application.Interfaces;

public interface IChecklistItemService
{
    Task<List<ChecklistItemDto>> GetByActivityIdAsync(int activityId, CancellationToken ct = default);

    Task<ChecklistItemDto?> GetByIdAsync(int id, CancellationToken ct = default);

    // Kastar RequestValidationException vid ogiltig text/sektion eller okänd aktivitet
    Task<ChecklistItemDto> CreateAsync(CreateChecklistItemRequest request, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task<bool> UpdateCompletedAsync(int id, bool completed, CancellationToken ct = default);
}
