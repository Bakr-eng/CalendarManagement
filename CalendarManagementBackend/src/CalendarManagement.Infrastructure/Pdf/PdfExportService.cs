using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using QuestPDF.Fluent;

namespace CalendarManagement.Infrastructure.Pdf;

public class PdfExportService : IPdfExportService
{

    public byte[] GenerateActivityPdf(
        ActivityDto activity,
        List<ActivityPdfSectionDto> sections)
    {
        var swedishTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

        var generatedAt = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow,
            swedishTimeZone);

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
                        column.Spacing(8);

                        // Aktivitetsinformation
                        column.Item()
                            .Text("Aktivitetsinformation")
                            .FontSize(16)
                            .Bold();

                        column.Item()
                            .Text($"Aktivitets ID: {activity.Id}");

                        column.Item()
                            .Text($"Typ: {activity.Type}");

                        column.Item()
                            .Text($"Datum: {activity.Date:yyyy-MM-dd}");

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

                        column.Item().Text($"Plats: {locationText}");

                        // Nya informationsfält
                        column.Item()
                            .PaddingTop(20)
                            .Text("Informationsstatus")
                            .FontSize(18)
                            .Bold();


                        foreach (var section in sections)
                        {
                            var total = section.Fields.Count;
                            var completed = section.Fields.Count(f => f.IsComplete);

                            var status = completed == 0
                                ? "Ej påbörjad"
                                : completed == total
                                    ? "Klar"
                                    : "Pågående";

                            var color = completed == 0
                                ? "#DC3545"
                                : completed == total
                                    ? "#28A745"
                                    : "#B8860B";

                            column.Item()
                                .PreventPageBreak()
                                .Column(sectionColumn =>
                                {
                                    sectionColumn.Spacing(8);

                                    sectionColumn.Item()
                                        .PaddingTop(16)
                                        .Text($"{section.Name} - {status} ({completed}/{total})")
                                        .FontSize(14)
                                        .Bold()
                                        .FontColor(color);

                                    foreach (var field in section.Fields)
                                    {
                                        var value =
                                            !string.IsNullOrWhiteSpace(field.Value)
                                                ? field.Value
                                                : field.ManuallyCompleted
                                                    ? "Klar manuellt (information saknas)"
                                                    : "Saknas";

                                        sectionColumn.Item()
                                            .Text($"{field.Label}: {value}");
                                    }
                                });
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Genererad: ");
                        text.Span(
                            generatedAt.ToString("yyyy-MM-dd HH:mm"));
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
