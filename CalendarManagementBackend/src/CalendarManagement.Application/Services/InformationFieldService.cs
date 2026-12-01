using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

public class InformationFieldService(
    IInformationFieldRepository repository,
    IActivityRepository activityRepository)
    : IInformationFieldService
{
    private static readonly Dictionary<string, (string Key, string Label)[]>
        Definitions = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Hotell"] =
            [
                ("hotelName", "Hotellnamn"),
                ("hotelAddress", "Adress"),
                ("checkInTime", "Incheckningstid")
            ],

            ["Dagschema"] =
            [
                ("startTime", "Starttid"),
                ("endTime", "Sluttid"),
                ("scheduleNotes", "Beskrivning")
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
            ]

        };
    private static string GetSectionName(string section)
    {
        return Definitions.Keys.FirstOrDefault(
            s => string.Equals(
                s, section, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Okänd sektion.");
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
            throw new ArgumentException("Okänt informationsfält.");

        var value = request.Value?.Trim() ?? "";

        if (value.Length > 4000)
            throw new ArgumentException(
                "Texten får innehålla högst 4000 tecken.");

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

        return ToDto(key, label, field);
    }
}
