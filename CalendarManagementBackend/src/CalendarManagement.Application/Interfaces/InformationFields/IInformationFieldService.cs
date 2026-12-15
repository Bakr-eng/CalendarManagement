using CalendarManagement.Application.DTOs;

namespace CalendarManagement.Application.Interfaces;

public interface IInformationFieldService
{
    Task<List<InformationFieldDto>?> GetSectionAsync(
        int activityId,
        string section,
        CancellationToken ct = default);
    Task<InformationFieldDto?> SaveFieldAsync(
        int activityId,
        string section,
        string fieldKey,
        SaveInformationFieldRequest request,
        CancellationToken ct = default);
    List<InformationSectionDefinitionDto> GetCustomerSections();

    Task<List<ActivityPdfSectionDto>> GetAllSectionsAsync(
    int activityId,
    CancellationToken ct = default);
}
