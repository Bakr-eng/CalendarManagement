using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using Moq;

namespace CalendarManagement.Tests.Services;

public class AttachmentServiceTests
{
    private readonly Mock<IActivityRepository> _activityRepositoryMock;
    private readonly Mock<IAttachmentRepository> _attachmentRepositoryMock;
    private readonly Mock<IAttachmentStorage> _storageMock;

    private readonly AttachmentService _service;

    public AttachmentServiceTests()
    {
        _activityRepositoryMock = new Mock<IActivityRepository>();
        _attachmentRepositoryMock = new Mock<IAttachmentRepository>();
        _storageMock = new Mock<IAttachmentStorage>();

        _service = new AttachmentService(
            _activityRepositoryMock.Object,
            _attachmentRepositoryMock.Object,
            _storageMock.Object);
    }
    [Fact]
    public async Task GetAllAsync_WhenNoAttachmentsExist_ReturnsEmptyList()
    {
        // Arrange
        _attachmentRepositoryMock
            .Setup(r => r.GetAllAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ActivityAttachment>());

        // Act
        var result = await _service.GetAllAsync(1);

        // Assert
        Assert.Empty(result);
    }
    [Fact]
    public async Task GetByIdAsync_WhenAttachmentDoesNotExist_ReturnsNull()
    {
        // Arrange
        _attachmentRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ActivityAttachment?)null);

        // Act
        var result = await _service.GetByIdAsync(1, 1);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public async Task GetByIdAsync_WhenAttachmentExists_ReturnsDto()
    {
        // Arrange
        var attachment = new ActivityAttachment
        {
            Id = 1,
            ActivityId = 1,
            FileName = "test.pdf",
            ContentType = "application/pdf",
            FileSize = 1000,
            UploadedAtUtc = DateTime.UtcNow
        };

        _attachmentRepositoryMock
            .Setup(r => r.GetByIdAsync(
                1,
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(attachment);

        // Act
        var result = await _service.GetByIdAsync(1, 1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("test.pdf", result.FileName);
        Assert.Equal("application/pdf", result.ContentType);
        Assert.Equal(1000, result.FileSize);
    }
    [Fact]
    public async Task DeleteAsync_WhenAttachmentDoesNotExist_ReturnsFalse()
    {
        // Arrange
        _attachmentRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ActivityAttachment?)null);

        // Act
        var result = await _service.DeleteAsync(1, 1);

        // Assert
        Assert.False(result);
    }
    [Fact]
    public async Task DeleteAsync_WhenAttachmentExists_DeletesFileAndReturnsTrue()
    {
        // Arrange
        var attachment = new ActivityAttachment
        {
            Id = 1,
            ActivityId = 1,
            FileName = "test.pdf",
            StoredFileName = "stored-test",
            ContentType = "application/pdf",
            FileSize = 1000
        };

        _attachmentRepositoryMock
            .Setup(r => r.GetByIdAsync(
                1,
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(attachment);

        // Act
        var result = await _service.DeleteAsync(1, 1);

        // Assert
        Assert.True(result);

        _attachmentRepositoryMock.Verify(
            r => r.DeleteAsync(
                attachment,
                It.IsAny<CancellationToken>()),
            Times.Once);

        _storageMock.Verify(
            s => s.DeleteAsync(
                "stored-test",
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
    [Fact]
    public async Task UploadAsync_WhenActivityDoesNotExist_ReturnsNull()
    {
        // Arrange
        using var stream = new MemoryStream();

        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Activity?)null);

        // Act
        var result = await _service.UploadAsync(
            1,
            "test.pdf",
            100,
            stream);

        // Assert
        Assert.Null(result);

        _attachmentRepositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<ActivityAttachment>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
    [Fact]
    public async Task UploadAsync_InvalidFileType_ThrowsValidationException()
    {
        // Arrange
        using var stream = new MemoryStream();

        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Activity { Id = 1 });

        // Act + Assert
        await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.UploadAsync(
                1,
                "virus.exe",
                100,
                stream));

        _attachmentRepositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<ActivityAttachment>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
    [Fact]
    public async Task UploadAsync_FileTooLarge_ThrowsValidationException()
    {
        // Arrange
        using var stream = new MemoryStream();

        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Activity { Id = 1 });

        // Act + Assert
        await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.UploadAsync(
                1,
                "test.pdf",
                101L * 1024 * 1024, // 101 MB
                stream));

        _attachmentRepositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<ActivityAttachment>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
    [Fact]
    public async Task UploadAsync_ValidFile_ReturnsAttachmentDto()
    {
        // Arrange
        using var stream = new MemoryStream(new byte[] { 1, 2, 3 });

        _activityRepositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Activity { Id = 1 });

        _attachmentRepositoryMock
            .Setup(r => r.AddAsync(
                It.IsAny<ActivityAttachment>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.UploadAsync(
            1,
            "test.pdf",
            3,
            stream);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ActivityId);
        Assert.Equal("test.pdf", result.FileName);
        Assert.Equal("application/pdf", result.ContentType);
        Assert.Equal(3, result.FileSize);

        _storageMock.Verify(
            s => s.SaveAsync(
                It.IsAny<string>(),
                It.IsAny<Stream>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _attachmentRepositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<ActivityAttachment>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
