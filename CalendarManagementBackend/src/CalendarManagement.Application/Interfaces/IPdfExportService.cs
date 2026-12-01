using CalendarManagement.Application.DTOs;

namespace CalendarManagement.Application.Interfaces;

public interface IPdfExportService
{
    byte[] GenerateActivityPdf(
        ActivityDto activity,
        List<ActivityPdfSectionDto> sections);

    byte[] GenerateMonthPdf(
        List<ActivityDto> activities,
        int year,
        int month);
}
