using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Services;
using QuestPDF.Infrastructure;

namespace CalendarManagement.Tests.Services;

public class PdfExportServiceTests
{
    private readonly PdfExportService _service;

    public PdfExportServiceTests()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        _service = new PdfExportService();
    }
    [Fact]
    public void GenerateActivityPdf_ReturnsPdfBytes()
    {
        // Arrange
        var activity = new ActivityDto
        {
            Id = 1,
            Type = "Gig",
            Date = DateTime.Today
        };

        var sections = new List<ActivityPdfSectionDto>();

        // Act
        var result = _service.GenerateActivityPdf(
            activity,
            sections);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }
    [Fact]
    public void GenerateMonthPdf_ReturnsPdfBytes()
    {
        // Arrange
        var service = new PdfExportService();

        var activities = new List<ActivityDto>();

        // Act
        var result = service.GenerateMonthPdf(
            activities,
            2026,
            11);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

}


