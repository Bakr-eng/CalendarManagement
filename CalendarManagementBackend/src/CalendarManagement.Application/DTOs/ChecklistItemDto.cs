namespace CalendarManagement.Application.DTOs;

// Det frontend får tillbaka – aldrig själva entiteten
public record ChecklistItemDto(
    int Id,
    int ActivityId,
    string Section,
    string Text,
    bool Completed);
