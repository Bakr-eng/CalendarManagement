using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Domain.Enums;

namespace CalendarManagement.Application.Services;

// Allt kunden gör via länken går genom den här klassen.
// Varje metod börjar med att kontrollera att länken finns och inte har gått ut.
public class PublicCustomerLinkService(
    ICustomerLinkRepository linkRepository,
    IActivityRepository activityRepository,
    IInformationFieldService informationFields,
    IAttachmentService attachments,
    ICustomerSubmissionRepository submissions, // NY: Joels tabell för förslag
    TimeProvider time) : IPublicCustomerLinkService
{
    // Kundens anteckningar sparas som ett eget fält i sektionen Övrigt
    // (se Definitions i InformationFieldService). Personalens fält extraNotes rörs inte.
    public const string NotesSection = "Övrigt";
    public const string NotesFieldKey = "customerNotes";

    public const int MaxValueLength = 4000; // samma som övriga informationsfält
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


    public async Task<PublicSubmissionFormDto?> GetSubmissionFormAsync(string token, CancellationToken ct = default)
    {
        var link = await FindValidLinkAsync(token, ct);
        if (link is null)
        {
            return null;
        }

        var sections = informationFields.GetCustomerSections();
        var sent = await submissions.GetByActivityAsync(link.ActivityId, ct);

        // Nyast först
        var sentDtos = sent
            .OrderByDescending(s => s.SubmittedAtUtc)
            .Select(s => ToDto(s, sections))
            .ToList();

        return new PublicSubmissionFormDto(sections, sentDtos);
    }

    public async Task<List<PublicSubmissionDto>?> SubmitSectionAsync(
        string token, SubmitSectionRequest request, CancellationToken ct = default)
    {
        var link = await FindValidLinkAsync(token, ct);
        if (link is null)
        {
            return null;
        }

        var sections = informationFields.GetCustomerSections();

        //  Finns sektionen? (Övrigt är inte med – där skriver kunden direkt)
        var section = sections.FirstOrDefault(s =>
            string.Equals(s.Section, request.Section, StringComparison.OrdinalIgnoreCase));

        if (section is null)
        {
            throw ValidationError("section", "Okänd sektion.");
        }

        //  Kontrollera varje fält. Tomma fält hoppas över.
        var errors = new Dictionary<string, string[]>();
        var created = new List<CustomerSubmission>();
        var now = time.GetUtcNow().UtcDateTime;

        foreach (var (fieldKey, rawValue) in request.Values ?? new Dictionary<string, string?>())
        {
            var value = rawValue?.Trim() ?? "";
            if (value.Length == 0)
            {
                continue;
            }

            var field = section.Fields.FirstOrDefault(f =>
                string.Equals(f.Key, fieldKey, StringComparison.OrdinalIgnoreCase));

            if (field is null)
            {
                errors[fieldKey] = ["Okänt fält."];
                continue;
            }

            if (value.Length > MaxValueLength)
            {
                errors[field.Key] = [$"Texten får innehålla högst {MaxValueLength} tecken."];
                continue;
            }

            created.Add(new CustomerSubmission
            {
                ActivityId = link.ActivityId,
                Section = section.Section, // rätt stavning, t.ex. "Hotell"
                FieldKey = field.Key,
                Value = value,
                Status = SubmissionStatus.Pending, // admin måste godkänna
                SubmittedAtUtc = now
            });
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        if (created.Count == 0)
        {
            throw ValidationError("values", "Fyll i minst ett fält.");
        }

        //  Spara alla på en gång
        foreach (var submission in created)
        {
            await submissions.AddAsync(submission, ct);
        }
        await submissions.SaveChangesAsync(ct);

        return created.Select(s => ToDto(s, sections)).ToList();
    }

    private static PublicSubmissionDto ToDto(
        CustomerSubmission submission, List<InformationSectionDefinitionDto> sections)
    {
        // Visa "Hotellnamn" i stället för "hotelName"
        var label = sections
            .FirstOrDefault(s => s.Section == submission.Section)?
            .Fields.FirstOrDefault(f => f.Key == submission.FieldKey)?
            .Label ?? submission.FieldKey;

        return new PublicSubmissionDto(
            submission.Section,
            submission.FieldKey,
            label,
            submission.Value,
            submission.Status,
            submission.SubmittedAtUtc);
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
        ValidationError("file", message);

    private static RequestValidationException ValidationError(string field, string message) =>
        new(new Dictionary<string, string[]> { [field] = [message] });
}
