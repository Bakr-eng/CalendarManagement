using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

// Allt kunden gör via länken går genom den här klassen.
// Varje metod börjar med att kontrollera att länken finns och inte har gått ut.
public class PublicCustomerLinkService(
    ICustomerLinkRepository linkRepository,
    IActivityRepository activityRepository,
    IInformationFieldService informationFields,
    IAttachmentService attachments,
    TimeProvider time) : IPublicCustomerLinkService
{
    // Kundens anteckningar sparas som ett eget fält i sektionen Övrigt
    // (se Definitions i InformationFieldService). Personalens fält extraNotes rörs inte.
    public const string NotesSection = "Övrigt";
    public const string NotesFieldKey = "customerNotes";

    public const long MaxImageSize = 10L * 1024 * 1024; // 10 MB
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    public async Task<PublicActivityDto?> GetAsync(string token, CancellationToken ct = default)
    {
        var link = await FindValidLinkAsync(token, ct);
        if (link is null)
        {
            return null;
        }

        var activity = await activityRepository.GetByIdAsync(link.ActivityId, ct);
        if (activity is null)
        {
            return null;
        }

        var notesSection = await informationFields.GetSectionAsync(link.ActivityId, NotesSection, ct);
        var notes = notesSection?.FirstOrDefault(f => f.FieldKey == NotesFieldKey)?.Value ?? "";

        return new PublicActivityDto(
            activity.Date,
            activity.Type,
            activity.Location?.Name,
            activity.Location?.City,
            notes,
            link.ExpiresAtUtc);
    }

    public async Task<bool> SaveNotesAsync(
        string token, SaveCustomerNotesRequest request, CancellationToken ct = default)
    {
        var link = await FindValidLinkAsync(token, ct);
        if (link is null)
        {
            return false;
        }

        // Samma validering som övriga fält (max längd -> 400)
        var saved = await informationFields.SaveFieldAsync(
            link.ActivityId,
            NotesSection,
            NotesFieldKey,
            new SaveInformationFieldRequest(request.Value, ManuallyCompleted: false),
            ct);

        return saved is not null;
    }

    public async Task<AttachmentDto?> UploadImageAsync(
        string token, string fileName, long fileSize, Stream content, CancellationToken ct = default)
    {
        var link = await FindValidLinkAsync(token, ct);
        if (link is null)
        {
            return null;
        }

        // Kunden får bara ladda upp bilder, max 10 MB.
        // (Personalen får fler filtyper och större filer – det kontrolleras i AttachmentService.)
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!ImageExtensions.Contains(extension))
        {
            throw FileError("Bara bilder (jpg, png, webp, gif) kan laddas upp.");
        }

        if (fileSize > MaxImageSize)
        {
            throw FileError("Bilden får vara högst 10 MB.");
        }

        return await attachments.UploadAsync(link.ActivityId, fileName, fileSize, content, ct);
    }

    private async Task<ActivityCustomerLink?> FindValidLinkAsync(
        string token, CancellationToken ct)
    {
        // Snabb kontroll innan databasen: en riktig token är alltid 64 tecken
        if (string.IsNullOrWhiteSpace(token) || token.Length != 64)
        {
            return null;
        }

        var link = await linkRepository.GetByTokenAsync(token, ct);

        // Finns inte, eller har gått ut
        if (link is null || link.ExpiresAtUtc <= time.GetUtcNow().UtcDateTime)
        {
            return null;
        }

        return link;
    }

    private static RequestValidationException FileError(string message) =>
        new(new Dictionary<string, string[]> { ["file"] = [message] });
}
