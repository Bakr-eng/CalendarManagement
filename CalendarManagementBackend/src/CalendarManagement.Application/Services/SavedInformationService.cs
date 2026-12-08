using System.Text.Json;
using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

public class SavedInformationService(
    ISavedInformationRepository repository)
    : ISavedInformationService
{
    private static readonly Dictionary<string, string[]>
        AllowedFields = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Hotell"] =
            [
                "hotelName",
                "hotelAddress",
                "checkInTime"
            ],
            ["Kontakt"] =
            [
                "contactName",
                "contactPhone",
                "contactEmail"
            ],
            ["Plats"] =
            [
                "venueName",
                "venueAddress",
                "loadInTime"
            ]
        };
    private static string GetSection(string section)
    {
        return AllowedFields.Keys.FirstOrDefault(
            key => string.Equals(
                key, section,
                StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Okänd sektion.");
    }
    private static string Normalize(string value)
    {
        var trimmed = string.Join(
            " ",
            value.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));

        return trimmed.ToUpperInvariant();
    }
    private static Dictionary<string, string> ReadFields(
        string json)
    {
        return JsonSerializer.Deserialize<
            Dictionary<string, string>>(json)
            ?? new Dictionary<string, string>();
    }
    private static SavedInformationDto ToDto(
        SavedInformationEntry entry)
    {
        return new SavedInformationDto(
            entry.Id,
            entry.Section,
            entry.Name,
            ReadFields(entry.FieldsJson));
    }
    public async Task<List<SavedInformationDto>> SearchAsync(
        string section,
        string? query,
        CancellationToken ct = default)
    {
        var sectionName = GetSection(section);

        var normalizedQuery = Normalize(query ?? "");

        var entries = await repository.SearchAsync(
            sectionName,
            normalizedQuery,
            ct);

        return entries.Select(ToDto).ToList();
    }
    public async Task<SavedInformationDto> SaveAsync(
        SaveSavedInformationRequest request,
        CancellationToken ct = default)
    {
        var sectionName = GetSection(request.Section);

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException(
                "Namnet får inte vara tomt.");

        var name = string.Join(
            " ",
            request.Name.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));

        if (name.Length > 200)
            throw new ArgumentException(
                "Namnet får innehålla högst 200 tecken.");

        var normalizedName = Normalize(name);
        var allowed = AllowedFields[sectionName];

        var newFields = new Dictionary<string, string>();

        foreach (var (key, value) in
                 request.Fields ?? new Dictionary<string, string>())
        {
            if (!allowed.Contains(key))
                throw new ArgumentException(
                    $"Okänt informationsfält: {key}");

            var cleanedValue = value?.Trim() ?? "";

            if (cleanedValue.Length > 4000)
                throw new ArgumentException(
                    $"Fältet {key} är för långt.");

            if (!string.IsNullOrWhiteSpace(cleanedValue))
                newFields[key] = cleanedValue;
        }

        // Första fältet identifierar den sparade posten.
        newFields[allowed[0]] = name;

        var entry = await repository.GetByNameAsync(
            sectionName,
            normalizedName,
            ct);

        if (entry is null)
        {
            entry = new SavedInformationEntry
            {
                Section = sectionName,
                Name = name,
                NormalizedName = normalizedName,
                FieldsJson = JsonSerializer.Serialize(newFields),
                UpdatedAtUtc = DateTime.UtcNow
            };

            await repository.AddAsync(entry, ct);
        }
        else
        {
            var existingFields = ReadFields(entry.FieldsJson);

            // Behåll fält som inte skickats i detta anrop.
            foreach (var (key, value) in newFields)
            {
                existingFields[key] = value;
            }

            entry.Name = name;
            entry.FieldsJson = JsonSerializer.Serialize(
                existingFields);
            entry.UpdatedAtUtc = DateTime.UtcNow;
        }

        await repository.SaveChangesAsync(ct);

        return ToDto(entry);
    }
}
