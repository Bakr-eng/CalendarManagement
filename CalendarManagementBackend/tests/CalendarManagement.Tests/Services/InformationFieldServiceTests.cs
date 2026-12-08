using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace CalendarManagement.Tests.Services;

public class InformationFieldServiceTests
{
    private readonly Mock<IInformationFieldRepository> _repositoryMock;
    private readonly Mock<IActivityRepository> _activityRepositoryMock;

    private readonly InformationFieldService _service;

    public InformationFieldServiceTests()
    {
        _repositoryMock = new Mock<IInformationFieldRepository>();
        _activityRepositoryMock = new Mock<IActivityRepository>();


        _service = new InformationFieldService(
            _repositoryMock.Object,
            _activityRepositoryMock.Object,
            new Mock<ISavedInformationService>().Object,
            new Mock<ILogger<InformationFieldService>>().Object);
    }
    [Fact]
    public async Task GetSectionAsync_WhenActivityDoesNotExist_ReturnsNull()
    {
        // Arrange
        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Activity?)null);

        // Act
        var result = await _service.GetSectionAsync(
            1,
            "Hotell");

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public async Task GetSectionAsync_WhenSectionHasNoSavedFields_ReturnsDefaultFields()
    {
        // Arrange
        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Activity
            {
                Id = 1
            });

        _repositoryMock
            .Setup(r => r.GetBySectionAsync(
                1,
                "Hotell",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ActivityInformationField>());

        // Act
        var result = await _service.GetSectionAsync(
            1,
            "Hotell");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);

        Assert.Equal("hotelName", result[0].FieldKey);
        Assert.Equal("Hotellnamn", result[0].Label);

        Assert.Equal("hotelAddress", result[1].FieldKey);
        Assert.Equal("Adress", result[1].Label);

        Assert.Equal("checkInTime", result[2].FieldKey);
        Assert.Equal("Incheckningstid", result[2].Label);
    }
    [Fact]
    public async Task SaveFieldAsync_WhenActivityDoesNotExist_ReturnsNull()
    {
        // Arrange
        var request = new SaveInformationFieldRequest(
            "Testvärde",
            false);

        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Activity?)null);

        // Act
        var result = await _service.SaveFieldAsync(
            1,
            "Hotell",
            "hotelName",
            request);

        // Assert
        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<ActivityInformationField>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
    [Fact]
    public async Task SaveFieldAsync_UnknownField_ThrowsValidationException()
    {
        // Arrange
        var request = new SaveInformationFieldRequest(
            "Testvärde",
            false);

        // Act
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.SaveFieldAsync(
                1,
                "Hotell",
                "unknownField",
                request));

        // Assert – felet gäller fältet, och inget sparades
        Assert.True(exception.Errors.ContainsKey("fieldKey"));

        _repositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<ActivityInformationField>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
    [Fact]
    public async Task SaveFieldAsync_CreatesNewField()
    {
        // Arrange
        var request = new SaveInformationFieldRequest(
            "Grand Hotel",
            false);

        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Activity
            {
                Id = 1
            });

        _repositoryMock
            .Setup(r => r.GetByKeyAsync(
                1,
                "Hotell",
                "hotelName",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ActivityInformationField?)null);

        // Act
        var result = await _service.SaveFieldAsync(
            1,
            "Hotell",
            "hotelName",
            request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("hotelName", result.FieldKey);
        Assert.Equal("Hotellnamn", result.Label);
        Assert.Equal("Grand Hotel", result.Value);
        Assert.False(result.ManuallyCompleted);

        _repositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<ActivityInformationField>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
    [Fact]
    public async Task SaveFieldAsync_UpdatesExistingField()
    {
        // Arrange
        var field = new ActivityInformationField
        {
            ActivityId = 1,
            Section = "Hotell",
            FieldKey = "hotelName",
            Value = "Gammalt hotell",
            ManuallyCompleted = false
        };

        var request = new SaveInformationFieldRequest(
            "Grand Hotel",
            true);

        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Activity
            {
                Id = 1
            });

        _repositoryMock
            .Setup(r => r.GetByKeyAsync(
                1,
                "Hotell",
                "hotelName",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(field);

        // Act
        var result = await _service.SaveFieldAsync(
            1,
            "Hotell",
            "hotelName",
            request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("hotelName", result.FieldKey);
        Assert.Equal("Grand Hotel", result.Value);
        Assert.True(result.ManuallyCompleted);

        Assert.Equal("Grand Hotel", field.Value);
        Assert.True(field.ManuallyCompleted);

        _repositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<ActivityInformationField>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }


}
