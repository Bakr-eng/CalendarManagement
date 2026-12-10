namespace CalendarManagement.Domain.Entities;

public class ChecklistItem
{

    public const int SectionMaxLength = 50;
    public const int TextMaxLength = 500;
    public int Id { get; set; }

    public int ActivityId { get; set; }

    public string Section { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public bool Completed { get; set; }

    public Activity Activity { get; set; } = null!;
}
