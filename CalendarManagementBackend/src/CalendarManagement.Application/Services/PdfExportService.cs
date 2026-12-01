using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

public class PdfExportService : IPdfExportService
{
    public byte[] GenerateActivityPdf(
    ActivityDto activity,
    List<ChecklistItem> checklistItems)
{
    return Document.Create(container =>
    {
        container.Page(page =>
        {
            page.Margin(30);

            page.Header()
                .Text("Aktivitetsrapport")
                .FontSize(24)
                .SemiBold();
                

            page.Content()
                .PaddingTop(20)
                .Column(column =>
                {
                    column.Item()
                        .Text("Aktivitetsinformation")
                        .FontSize(16)
                        .Bold();

                    column.Item().PaddingTop(10);

                    column.Item().Text($"Aktivitets ID: {activity.Id}");

                    column.Item().Text(
                        $"Typ: {activity.Type}");

                    column.Item().Text(
                        $"Datum: {activity.Date:yyyy-MM-dd}");

                    column.Item().Text(
                        $"Ansvarig person: {activity.ResponsiblePersonName ?? "Inte tilldelad"}");

                    column.Item().Text(
                        $"Kund: {activity.CustomerName ?? "Ingen kund"}");

                    var locationText =
                        activity.LocationName ?? "Ingen plats";

                    if (!string.IsNullOrWhiteSpace(activity.LocationCity))
                    {
                        locationText += $", {activity.LocationCity}";
                    }

                    column.Item().Text(
                        $"Plats: {locationText}");

                    column.Item().PaddingTop(20);

                    column.Item()
                        .Text("Checklista")
                        .FontSize(16)
                        .Bold();

                    var sections = checklistItems
                        .GroupBy(x => x.Section)
                        .OrderBy(x => x.Key);

                    foreach (var section in sections)
                    {
                        column.Item()
                            .PaddingTop(10)
                            .Text(section.Key)
                            .Bold();

                        foreach (var item in section)
                        {
                            var marker = item.Completed
                                ? "[X]"
                                : "[ ]";

                            column.Item().Text(
                                $"    {marker} {item.Text}");
                        }
                    }
                });

            page.Footer()
                .AlignCenter()
                .Text(text =>
                {
                    text.Span("Genererad: ");
                    text.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                });
        });
    }).GeneratePdf();
}

public byte[] GenerateMonthPdf(
    List<ActivityDto> activities,
    int year,
    int month)
{
    return Document.Create(container =>
    {
        container.Page(page =>
        {
            page.Margin(30);

            page.Header()
                .Text($"Månadsrapport {year}-{month:D2}")
                .FontSize(24)
                .SemiBold();

            page.Content()
    .Column(column =>
    {
        column.Item()
           .Text("Aktiviteter")
           .FontSize(16)
           .Bold();

        column.Item().PaddingTop(10);
        column.Item()
            .Text($"Antal aktiviteter: {activities.Count}")
            .Bold();

        column.Item().PaddingTop(10);

        foreach (var activity in activities)
        {
            column.Item().Text(
                $"{activity.Date:yyyy-MM-dd} | {activity.Type} | {activity.ResponsiblePersonName ?? "Ej tilldelad"}");
        }
    });
        });
    }).GeneratePdf();
}
}