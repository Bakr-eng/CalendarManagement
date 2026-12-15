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
