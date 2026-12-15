using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Domain.Enums;
using Moq;

namespace CalendarManagement.Tests.Services;

public class PublicCustomerLinkServiceTests
{
    private static readonly DateTime Now = new(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);
    private static readonly string ValidToken = new('A', 64);

    private readonly Mock<ICustomerLinkRepository> _linkRepositoryMock = new();
    private readonly Mock<IActivityRepository> _activityRepositoryMock = new();
    private readonly Mock<IInformationFieldService> _informationFieldsMock = new();
    private readonly Mock<IAttachmentService> _attachmentsMock = new();
    private readonly Mock<ICustomerSubmissionRepository> _submissionsMock = new();
    private readonly PublicCustomerLinkService _service;

    public PublicCustomerLinkServiceTests()
    {
        _service = new PublicCustomerLinkService(
            _linkRepositoryMock.Object,
            _activityRepositoryMock.Object,
            _informationFieldsMock.Object,
            _attachmentsMock.Object,
            _submissionsMock.Object,
            new FixedTimeProvider(Now));

        // Sektionerna kunden får föreslå (en förenklad lista för testerna)
        _informationFieldsMock
            .Setup(s => s.GetCustomerSections())
            .Returns(new List<InformationSectionDefinitionDto>
            {
                new("Hotell", new List<InformationFieldDefinitionDto>
                {
                    new("hotelName", "Hotellnamn"),
                    new("checkInTime", "Incheckningstid")
                })
            });
    }

    // ---------- Länken ----------

    [Fact]
    public async Task GetAsync_WrongTokenLength_ReturnsNullWithoutDatabase()
    {
        // Act
        var result = await _service.GetAsync("kort");

        // Assert
        Assert.Null(result);
        _linkRepositoryMock.Verify(
            r => r.GetByTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAsync_UnknownToken_ReturnsNull()
    {
        // Arrange
        SetupLink(null);

        // Act
        var result = await _service.GetAsync(ValidToken);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAsync_ExpiredLink_ReturnsNull()
    {
        // Arrange – gick ut för en minut sedan
        SetupLink(Link(expiresAtUtc: Now.AddMinutes(-1)));

        // Act
        var result = await _service.GetAsync(ValidToken);

        // Assert
        Assert.Null(result);
        _activityRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAsync_ValidLink_ReturnsActivityAndCustomerNotes()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(3)));

        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Activity
            {
                Id = 1,
                Date = new DateTime(2027, 1, 20),
                Type = "Gig",
                Location = new Location { Name = "Arenan", City = "Nyköping" }
            });

        _informationFieldsMock
            .Setup(s => s.GetSectionAsync(1, "Övrigt", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<InformationFieldDto>
            {
                new("extraNotes", "Extra information", "Intern text", false, true),
                new("customerNotes", "Kundens anteckningar", "Hej från kunden", false, true)
            });

        // Act
        var result = await _service.GetAsync(ValidToken);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Gig", result.Type);
        Assert.Equal("Arenan", result.LocationName);
        Assert.Equal("Hej från kunden", result.CustomerNotes); // inte personalens text
    }

    // ---------- Anteckningar ----------

    [Fact]
    public async Task SaveNotesAsync_ExpiredLink_ReturnsFalseAndSavesNothing()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(-1)));

        // Act
        var result = await _service.SaveNotesAsync(ValidToken, new SaveCustomerNotesRequest("Text"));

        // Assert
        Assert.False(result);
        _informationFieldsMock.Verify(s => s.SaveFieldAsync(
            It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<SaveInformationFieldRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SaveNotesAsync_ValidLink_SavesInCustomerNotesField()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(3)));

        _informationFieldsMock
            .Setup(s => s.SaveFieldAsync(1, "Övrigt", "customerNotes",
                It.IsAny<SaveInformationFieldRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InformationFieldDto("customerNotes", "Kundens anteckningar", "Text", false, true));

        // Act
        var result = await _service.SaveNotesAsync(ValidToken, new SaveCustomerNotesRequest("Text"));

        // Assert
        Assert.True(result);
        _informationFieldsMock.Verify(s => s.SaveFieldAsync(1, "Övrigt", "customerNotes",
            It.Is<SaveInformationFieldRequest>(r => r.Value == "Text"), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ---------- Bilder ----------

    [Fact]
    public async Task UploadImageAsync_PdfFile_ThrowsValidationException()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(3)));

        // Act + Assert
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.UploadImageAsync(ValidToken, "kontrakt.pdf", 1000, Stream.Null));

        Assert.True(exception.Errors.ContainsKey("file"));
        VerifyNoUpload();
    }

    [Fact]
    public async Task UploadImageAsync_TooLarge_ThrowsValidationException()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(3)));

        // Act + Assert
        await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.UploadImageAsync(ValidToken, "bild.jpg", 11L * 1024 * 1024, Stream.Null));

        VerifyNoUpload();
    }

    [Fact]
    public async Task UploadImageAsync_ValidImage_UploadsToActivity()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(3)));

        _attachmentsMock
            .Setup(a => a.UploadAsync(1, "scen.png", 5000, It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AttachmentDto(10, 1, "scen.png", "image/png", 5000, Now));

        // Act
        var result = await _service.UploadImageAsync(ValidToken, "scen.png", 5000, Stream.Null);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("scen.png", result.FileName);
    }

    // ---------- Förslag (Hotell, Resa, Teknik ...) ----------

    [Fact]
    public async Task SubmitSectionAsync_ExpiredLink_ReturnsNullAndSavesNothing()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(-1)));

        // Act
        var result = await _service.SubmitSectionAsync(
            ValidToken, new SubmitSectionRequest("Hotell", new() { ["hotelName"] = "Stadshotellet" }));

        // Assert
        Assert.Null(result);
        VerifyNoSubmissionSaved();
    }

    [Fact]
    public async Task SubmitSectionAsync_UnknownSection_ThrowsValidationException()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(3)));

        // Act + Assert
        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _service.SubmitSectionAsync(
                ValidToken, new SubmitSectionRequest("Övrigt", new() { ["extraNotes"] = "Hej" })));

        Assert.True(exception.Errors.ContainsKey("section"));
        VerifyNoSubmissionSaved();
    }

   

    

    [Fact]
    public async Task SubmitSectionAsync_ValidValues_SavesPendingSubmissions()
    {
        // Arrange
        SetupLink(Link(expiresAtUtc: Now.AddDays(3)));

        var request = new SubmitSectionRequest("hotell", new()
        {
            ["hotelName"] = " Stadshotellet ",
            ["checkInTime"] = "15:00",
        });

        // Act
        var result = await _service.SubmitSectionAsync(ValidToken, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, s => Assert.Equal(SubmissionStatus.Pending, s.Status));
        Assert.Contains(result, s => s.Label == "Hotellnamn" && s.Value == "Stadshotellet");

        _submissionsMock.Verify(r => r.AddAsync(
            It.Is<CustomerSubmission>(s =>
                s.ActivityId == 1 && s.Section == "Hotell" && s.Status == SubmissionStatus.Pending),
            It.IsAny<CancellationToken>()), Times.Exactly(2));
        _submissionsMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // ---------- Hjälpmetoder ----------

    private static ActivityCustomerLink Link(DateTime expiresAtUtc) =>
        new() { Id = 1, ActivityId = 1, Token = ValidToken, ExpiresAtUtc = expiresAtUtc };

    private void SetupLink(ActivityCustomerLink? link)
    {
        _linkRepositoryMock
            .Setup(r => r.GetByTokenAsync(ValidToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(link);
    }

    private void VerifyNoUpload()
    {
        _attachmentsMock.Verify(a => a.UploadAsync(
            It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>(),
            It.IsAny<Stream>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private void VerifyNoSubmissionSaved()
    {
        _submissionsMock.Verify(
            r => r.AddAsync(It.IsAny<CustomerSubmission>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private class FixedTimeProvider(DateTime utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(utcNow);
    }
}
