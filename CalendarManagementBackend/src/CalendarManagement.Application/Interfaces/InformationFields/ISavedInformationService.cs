using CalendarManagement.Application.DTOs;

namespace CalendarManagement.Application.Interfaces;

public interface ISavedInformationService
{
    Task<List<SavedInformationDto>> SearchAsync(
        string section,
        string? query,
        CancellationToken ct = default);
    Task<SavedInformationDto> SaveAsync(
        SaveSavedInformationRequest request,
        CancellationToken ct = default);
}
