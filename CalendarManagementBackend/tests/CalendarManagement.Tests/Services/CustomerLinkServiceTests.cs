using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using Moq;

namespace CalendarManagement.Tests.Services;

public class CustomerLinkServiceTests
{
    // "Nu" i alla tester – samma tid varje gång
    private static readonly DateTime Now = new(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

    private readonly Mock<ICustomerLinkRepository> _repositoryMock = new();
    private readonly CustomerLinkService _service;

    public CustomerLinkServiceTests()
    {
        _service = new CustomerLinkService(_repositoryMock.Object, new FixedTimeProvider(Now));
    }

    // ---------- Create ----------

    [Fact]
    public async Task CreateAsync_ActivityDoesNotExist_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.ActivityExistsAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        // Act
        var result = await _service.CreateAsync(99);

        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(
            r => r.ReplaceAsync(It.IsAny<ActivityCustomerLink>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ActivityExists_CreatesLinkValidFor7Days()
    {
        // Arrange
        _repositoryMock.Setup(r => r.ActivityExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        var result = await _service.CreateAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(Now.AddDays(7), result.ExpiresAtUtc);
        Assert.Equal(64, result.Token.Length);

        _repositoryMock.Verify(r => r.ReplaceAsync(
            It.Is<ActivityCustomerLink>(l => l.ActivityId == 1 && l.Token == result.Token),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_TwoLinks_GetDifferentTokens()
    {
        // Arrange
        _repositoryMock.Setup(r => r.ActivityExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        var first = await _service.CreateAsync(1);
        var second = await _service.CreateAsync(1);

        // Assert
        Assert.NotEqual(first!.Token, second!.Token);
    }

    // ---------- Get ----------

    [Fact]
    public async Task GetAsync_NoLink_ReturnsNull()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByActivityIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ActivityCustomerLink?)null);

        // Act
        var result = await _service.GetAsync(1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAsync_ExpiredLink_ReturnsNull()
    {
        // Arrange – länken gick ut för en minut sedan
        _repositoryMock
            .Setup(r => r.GetByActivityIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ActivityCustomerLink { ActivityId = 1, Token = "abc", ExpiresAtUtc = Now.AddMinutes(-1) });

        // Act
        var result = await _service.GetAsync(1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAsync_ValidLink_ReturnsLink()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByActivityIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ActivityCustomerLink { ActivityId = 1, Token = "abc", ExpiresAtUtc = Now.AddDays(3) });

        // Act
        var result = await _service.GetAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("abc", result.Token);
    }

    // ---------- Delete ----------

    [Fact]
    public async Task DeleteAsync_NoLink_ReturnsFalse()
    {
        // Arrange
        _repositoryMock.Setup(r => r.DeleteByActivityIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        Assert.False(result);
    }

    // En "klocka" som alltid visar samma tid
    private class FixedTimeProvider(DateTime utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(utcNow);
    }
}
