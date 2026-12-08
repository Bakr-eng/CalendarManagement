namespace CalendarManagement.Domain.Entities;

using CalendarManagement.Domain.Enums;

public class CustomerSubmission
{
    public int Id { get; set; }

    public int ActivityId { get; set; }

    public string Section { get; set; } = string.Empty;

    public string FieldKey { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
    public SubmissionStatus Status { get; set; }
    = SubmissionStatus.Pending;


    public DateTime SubmittedAtUtc { get; set; }

    public Activity Activity { get; set; } = null!;
}
