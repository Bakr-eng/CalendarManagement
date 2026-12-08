namespace CalendarManagement.Application.DTOs;

public record CreatePersonRequest(
    string Name,
    bool IsStaff = false,
    string? Email = null,
    string? Role = null,
    string? Password = null);
