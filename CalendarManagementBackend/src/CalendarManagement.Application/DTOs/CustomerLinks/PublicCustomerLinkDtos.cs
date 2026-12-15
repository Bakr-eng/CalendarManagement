using CalendarManagement.Domain.Enums;

namespace CalendarManagement.Application.DTOs;

// Det kunden ser när hen öppnar länken. Bara det kunden behöver –
// inga personnummer, ingen ansvarig person, inga interna anteckningar.
public record PublicActivityDto(
    DateTime Date,
    string Type,
    string? LocationName,
    string? LocationCity,
    string CustomerNotes,
    DateTime ExpiresAtUtc);

public record SaveCustomerNotesRequest(string? Value);


public record InformationFieldDefinitionDto(string Key, string Label);

public record InformationSectionDefinitionDto(string Section, List<InformationFieldDefinitionDto> Fields);

// Det kunden har skickat in och om admin har godkänt det
public record PublicSubmissionDto(
    string Section,
    string FieldKey,
    string Label,
    string Value,
    SubmissionStatus Status,
    DateTime SubmittedAtUtc);

// Allt kundens formulär behöver: vilka fält som finns + det kunden redan skickat
public record PublicSubmissionFormDto(
    List<InformationSectionDefinitionDto> Sections,
    List<PublicSubmissionDto> Submissions);

public record SubmitSectionRequest(string Section, Dictionary<string, string?> Values);
