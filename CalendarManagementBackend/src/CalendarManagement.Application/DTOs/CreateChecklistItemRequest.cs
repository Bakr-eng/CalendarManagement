namespace CalendarManagement.Application.DTOs;

// Det frontend skickar när en punkt skapas
public record CreateChecklistItemRequest(
    int ActivityId,
    string? Section,
    string? Text);
