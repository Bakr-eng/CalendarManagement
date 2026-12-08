

namespace CalendarManagement.Application.DTOs;

public record SavedInformationDto(
    int Id,
    string Section,
    string Name,
    Dictionary<string, string> Fields);
public record SaveSavedInformationRequest(
    string Section,
    string Name,
    Dictionary<string, string>? Fields);
