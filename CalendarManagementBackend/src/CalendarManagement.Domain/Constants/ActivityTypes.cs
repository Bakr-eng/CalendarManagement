namespace CalendarManagement.Domain.Constants;

// Tillåtna aktivitetstyper. Samma idé som Roles.cs: konstanter i stället för
// strängar utspridda i koden, så att man aldrig stavar fel.
public static class ActivityTypes
{
    public const string Gig = "Gig";
    public const string Private = "Private";
    public const string Rehearsal = "Rehearsal";
    public const string Vacation = "Vacation";
    public const string TravelDay = "Travel Day";
    public const string PreProduction = "Pre-production";
    public const string IndividualWork = "Individual Work";

    public static readonly string[] All =
    [
        Gig,
        Private,
        Rehearsal,
        Vacation,
        TravelDay,
        PreProduction,
        IndividualWork
    ];
}
