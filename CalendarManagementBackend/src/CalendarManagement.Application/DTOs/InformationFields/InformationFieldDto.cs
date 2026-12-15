namespace CalendarManagement.Application.DTOs;

public record InformationFieldDto(
string FieldKey,
string Label,
string Value,
bool ManuallyCompleted,
bool IsComplete);

public record SaveInformationFieldRequest(
    string? Value,
    bool ManuallyCompleted);
