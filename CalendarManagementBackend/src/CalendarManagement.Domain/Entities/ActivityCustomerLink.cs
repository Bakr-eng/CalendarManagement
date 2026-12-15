namespace CalendarManagement.Domain.Entities;

// En länk som admin skickar till kunden. Kunden kan öppna den utan att logga in.
public class ActivityCustomerLink
{
    public int Id { get; set; }
    public int ActivityId { get; set; }

    // Lång slumpad kod i länken, t.ex. /submit/3F9A...  Går inte att gissa.
    public string Token { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}
