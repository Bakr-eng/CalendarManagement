using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using Moq;

namespace CalendarManagement.Tests.Services;

// Tester för filtret år/månad i ActivityService.GetAllAsync
public class ActivityServiceFilterTests
{
    private readonly Mock<IActivityRepository> _repositoryMock = new();
    private readonly ActivityService _service;

    public ActivityServiceFilterTests()
    {
        _service = new ActivityService(
            _repositoryMock.Object,
            new Mock<IPersonRepository>().Object,
            new Mock<ICustomerRepository>().Object,
            new Mock<ILocationRepository>().Object);

        _repositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<ActivityFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Activity>());
    }

    private static ActivityFilter Filter(int? year, int? month) =>
        new(Search: null, CustomerId: null, LocationId: null, ResponsiblePersonId: null, Year: year, Month: month);

    [Theory]
    [InlineData(null, null)]  // inget filter
    [InlineData(2026, null)]  // bara år
    [InlineData(2026, 12)]    // år + månad
    public async Task GetAllAsync_ValidYearAndMonth_CallsRepository(int? year, int? month)
    {
        // Act
        await _service.GetAllAsync(Filter(year, month));

        // Assert
        _repositoryMock.Verify(
            r => r.GetAllAsync(It.IsAny<ActivityFilter>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [InlineData(null, 12, "year")]   // månad utan år
    [InlineData(2026, 13, "month")]  // månad 13 finns inte
    [InlineData(2026, 0, "month")]   // månad 0 finns inte
    [InlineData(1800, null, "year")] // år utanför 1900–2100
    [InlineData(9999, 12, "year")]   // år utanför 1900–2100
    public async Task GetAllAsync_InvalidYearOrMonth_ThrowsValidationException(
        int? year, int? month, string expectedKey)
    {
        // Act
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.GetAllAsync(Filter(year, month)));

        // Assert
        Assert.True(exception.Errors.ContainsKey(expectedKey));
        _repositoryMock.Verify(
            r => r.GetAllAsync(It.IsAny<ActivityFilter>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
