namespace CalendarManagement.Application.DTOs;

// Det admin får tillbaka. Frontend bygger själva länken: {origin}/submit/{Token}
public record CustomerLinkDto(string Token, DateTime ExpiresAtUtc); 
