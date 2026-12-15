namespace CalendarManagement.Application.DTOs;

public record UpdatePersonRequest(
    string Name,
    string? Email = null);
