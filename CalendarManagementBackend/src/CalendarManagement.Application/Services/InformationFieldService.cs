using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace CalendarManagement.Application.Services;

public class InformationFieldService(
    IInformationFieldRepository repository,
    IActivityRepository activityRepository,
    ISavedInformationService savedInformationService,
    ILogger<InformationFieldService> logger)
    : IInformationFieldService
{
    private static readonly Dictionary<string, (string Key, string Label)[]>
        Definitions = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Dagschema"] =
            [
                ("startTime", "Starttid"),
                ("endTime", "Sluttid"),
                ("scheduleNotes", "Beskrivning")
            ],

            ["Hotell"] =
            [
                ("hotelName", "Hotellnamn"),
                ("hotelAddress", "Adress"),
                ("checkInTime", "Incheckningstid")
            ],

            ["Resa"] =
            [
                ("departure", "Avreseplats"),
                ("destination", "Destination"),
                ("transport", "Transport")
            ],

            ["Teknik"] =
            [
                ("equipment", "Utrustning"),
                ("sound", "Ljud"),
                ("lighting", "Ljus")
            ],

            ["Kontakt"] =
            [
                ("contactName", "Kontaktperson"),
                ("contactPhone", "Telefonnummer"),
                ("contactEmail", "E-post")
            ],

            ["Plats"] =
            [
                ("venueName", "Arenanamn"),
                ("venueAddress", "Adress"),
                ("loadInTime", "Inlastningstid")
            ],

            ["Övrigt"] =
            [
                ("extraNotes", "Extra information"),
                ("customerNotes", "Kundens anteckningar")
            ]

        };
    // Övrigt är inte med – där skriver kunden direkt i sitt eget fält (customerNotes).
    public List<InformationSectionDefinitionDto> GetCustomerSections()
    {
        return Definitions
            .Where(section => !string.Equals(section.Key, "Övrigt", StringComparison.OrdinalIgnoreCase))
            .Select(section => new InformationSectionDefinitionDto(
                section.Key,
                section.Value
                    .Select(field => new InformationFieldDefinitionDto(field.Key, field.Label))
                    .ToList()))
            .ToList();
    }

    private static string GetSectionName(string section)
    {
        return Definitions.Keys.FirstOrDefault(
            s => string.Equals(
                s, section, StringComparison.OrdinalIgnoreCase))
            ?? throw ValidationError("section", "Okänd sektion.");
    }
    private static RequestValidationException ValidationError(string field, string message)
    {
        return new RequestValidationException(new Dictionary<string, string[]>
        {
            [field] = [message]
        });
    }

    private static InformationFieldDto ToDto(
        string key,
        string label,
        ActivityInformationField? field)
    {
        var value = field?.Value ?? "";
        var manuallyCompleted = field?.ManuallyCompleted ?? false;

        return new InformationFieldDto(
            key,
            label,
            value,
            manuallyCompleted,
            !string.IsNullOrWhiteSpace(value) || manuallyCompleted);
    }
    private async Task SaveReusableInformationAsync(
        int activityId,
        string section,
        CancellationToken ct)
    {
        var nameKey = section switch
        {
            "Hotell" => "hotelName",
            "Kontakt" => "contactName",
            "Plats" => "venueName",
            _ => null
        };

        if (nameKey is null)
            return;

        var fields = await GetSectionAsync(
            activityId, section, ct);

        if (fields is null)
            return;

        var values = fields
            .Where(f => !string.IsNullOrWhiteSpace(f.Value))
            .ToDictionary(
                f => f.FieldKey,
                f => f.Value.Trim());

        if (!values.TryGetValue(nameKey, out var name))
            return;

        if (values.Count < 2)
            return;

        await savedInformationService.SaveAsync(
            new SaveSavedInformationRequest(
                section,
                name,
                values),
            ct);
    }
    public async Task<List<ActivityPdfSectionDto>> GetAllSectionsAsync(
        int activityId,
        CancellationToken ct = default)
    {
        var savedFields = await repository.GetByActivityAsync(
            activityId, ct);

        return Definitions.Select(section =>
        {
            var fields = section.Value.Select(definition =>
            {
                var savedField = savedFields.FirstOrDefault(f =>
                    string.Equals(
                        f.Section,
                        section.Key,
                        StringComparison.OrdinalIgnoreCase) &&
                    f.FieldKey == definition.Key);

                return ToDto(
                    definition.Key,
                    definition.Label,
                    savedField);
            }).ToList();

            return new ActivityPdfSectionDto(
                section.Key,
                fields);
        }).ToList();
    }
    public async Task<List<InformationFieldDto>?> GetSectionAsync(
        int activityId,
        string section,
        CancellationToken ct = default)
    {
        var sectionName = GetSectionName(section);

        var activity = await activityRepository.GetByIdAsync(
            activityId, ct);

        if (activity is null)
            return null;

        var savedFields = await repository.GetBySectionAsync(
            activityId, sectionName, ct);

        return Definitions[sectionName]
            .Select(definition =>
            {
                var field = savedFields.FirstOrDefault(
                    f => f.FieldKey == definition.Key);

                return ToDto(
                    definition.Key,
                    definition.Label,
                    field);
            })
            .ToList();
    }
    public async Task<InformationFieldDto?> SaveFieldAsync(
        int activityId,
        string section,
        string fieldKey,
        SaveInformationFieldRequest request,
        CancellationToken ct = default)
    {
        var sectionName = GetSectionName(section);

        var definition = Definitions[sectionName]
            .Where(d => string.Equals(
                d.Key, fieldKey,
                StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (definition.Length == 0)
            throw ValidationError("fieldKey", "Okänt informationsfält.");

        var value = request.Value?.Trim() ?? "";

        var maxLength = sectionName == "Övrigt" ? 50000 : 4000;

        if (value.Length > maxLength)
            throw ValidationError(
                "value",
                $"Texten får innehålla högst {maxLength} tecken.");

        var activity = await activityRepository.GetByIdAsync(
            activityId, ct);

        if (activity is null)
            return null;

        var key = definition[0].Key;
        var label = definition[0].Label;

        var field = await repository.GetByKeyAsync(
            activityId, sectionName, key, ct);

        if (field is null)
        {
            field = new ActivityInformationField
            {
                ActivityId = activityId,
                Section = sectionName,
                FieldKey = key,
                Value = value,
                ManuallyCompleted = request.ManuallyCompleted
            };

            await repository.AddAsync(field, ct);
        }
        else
        {
            field.Value = value;
            field.ManuallyCompleted = request.ManuallyCompleted;
        }

        await repository.SaveChangesAsync(ct);

        try
        {
            await SaveReusableInformationAsync(
                activityId,
                sectionName,
                ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "Kunde inte spara återanvändbar information för aktivitet {ActivityId}.",
                activityId);
        }

        return ToDto(key, label, field);
    }
}
