namespace CalendarManagement.Application.DTOs;

public record PersonDto(
    int Id,
    string Name,
    bool IsStaff,
    string? Email,
    string? Role,
    string? AppUserId);
