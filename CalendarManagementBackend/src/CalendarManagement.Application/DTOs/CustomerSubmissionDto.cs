using CalendarManagement.Domain.Enums;

public record CustomerSubmissionDto(
    int Id,
    int ActivityId,
    string Section,
    string FieldKey,
    string Value,
    SubmissionStatus Status);

