using CalendarManagement.Application.DTOs;

namespace CalendarManagement.Application.Interfaces;

// Det kunden kan göra via länken (utan inloggning).
// null / false = länken finns inte eller har gått ut -> 404
public interface IPublicCustomerLinkService
{
    Task<PublicActivityDto?> GetAsync(string token, CancellationToken ct = default);

    Task<bool> SaveNotesAsync(string token, SaveCustomerNotesRequest request, CancellationToken ct = default);

    Task<PublicSubmissionFormDto?> GetSubmissionFormAsync(string token, CancellationToken ct = default);

    Task<List<PublicSubmissionDto>?> SubmitSectionAsync(
        string token, SubmitSectionRequest request, CancellationToken ct = default);

    Task<AttachmentDto?> UploadImageAsync(
        string token, string fileName, long fileSize, Stream content, CancellationToken ct = default);
}
