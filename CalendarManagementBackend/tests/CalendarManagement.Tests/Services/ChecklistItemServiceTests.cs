using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using Moq;

namespace CalendarManagement.Tests.Services;

public class ChecklistItemServiceTests
{
    private readonly Mock<IChecklistItemRepository> _repositoryMock = new();
    private readonly Mock<IActivityRepository> _activityRepositoryMock = new();
    private readonly ChecklistItemService _service;

    public ChecklistItemServiceTests()
    {
        _service = new ChecklistItemService(_repositoryMock.Object, _activityRepositoryMock.Object);

        // Aktivitet 1 finns, alla andra finns inte
        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Activity { Id = 1 });
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_SavesAndReturnsDto()
    {
        // Arrange
        var request = new CreateChecklistItemRequest(1, " Hotell ", " Boka rum ");

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.Equal("Hotell", result.Section);
        Assert.Equal("Boka rum", result.Text);
        Assert.False(result.Completed);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<ChecklistItem>(), It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(null, "text")]
    [InlineData("", "text")]
    [InlineData("   ", "text")]
    public async Task CreateAsync_EmptyText_ThrowsValidationException(string? text, string expectedKey)
    {
        // Arrange
        var request = new CreateChecklistItemRequest(1, "Hotell", text);

        // Act
        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _service.CreateAsync(request));

        // Assert
        Assert.True(exception.Errors.ContainsKey(expectedKey));
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_TooLongText_ThrowsValidationException()
    {
        // Arrange
        var request = new CreateChecklistItemRequest(1, "Hotell", new string('a', ChecklistItem.TextMaxLength + 1));

        // Act
        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _service.CreateAsync(request));

        // Assert
        Assert.True(exception.Errors.ContainsKey("text"));
    }

    [Fact]
    public async Task CreateAsync_UnknownActivity_ThrowsValidationException()
    {
        // Arrange – aktivitet 99 finns inte
        var request = new CreateChecklistItemRequest(99, "Hotell", "Boka rum");

        // Act
        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _service.CreateAsync(request));

        // Assert
        Assert.True(exception.Errors.ContainsKey("activityId"));
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<ChecklistItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_MissingItem_ReturnsFalse()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChecklistItem?)null);

        // Act
        var result = await _service.DeleteAsync(5);

        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.Remove(It.IsAny<ChecklistItem>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCompletedAsync_ExistingItem_UpdatesAndReturnsTrue()
    {
        // Arrange
        var item = new ChecklistItem { Id = 5, ActivityId = 1, Section = "Hotell", Text = "Boka rum" };
        _repositoryMock
            .Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(item);

        // Act
        var result = await _service.UpdateCompletedAsync(5, true);

        // Assert
        Assert.True(result);
        Assert.True(item.Completed);
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateCompletedAsync_MissingItem_ReturnsFalse()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChecklistItem?)null);

        // Act
        var result = await _service.UpdateCompletedAsync(5, true);

        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
