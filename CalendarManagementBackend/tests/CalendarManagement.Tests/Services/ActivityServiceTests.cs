using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarManagement.Tests.Services
{
    public class ActivityServiceTests
    {
        private readonly Mock<IActivityRepository> _activityRepositoryMock;
        private readonly Mock<IPersonRepository> _personRepositoryMock;
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly Mock<ILocationRepository> _locationRepositoryMock;

        private readonly ActivityService _service;

        public ActivityServiceTests()
        {
            _activityRepositoryMock = new();
            _personRepositoryMock = new();
            _customerRepositoryMock = new();
            _locationRepositoryMock = new();

            _service = new ActivityService(
                _activityRepositoryMock.Object,
                _personRepositoryMock.Object,
                _customerRepositoryMock.Object,
                _locationRepositoryMock.Object);
        }
        [Fact]
        public async Task GetByIdAsync_WhenActivityDoesNotExist_ReturnsNull()
        {
            // Arrange
            _activityRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Activity?)null);

            // Act
            var result = await _service.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        public async Task GetByIdAsync_WhenActivityExists_ReturnsDto()
        {
            // Arrange
            var activity = new Activity
            {
                Id = 1,
                Date = new DateTime(2026, 12, 1),
                Type = "Gig"
            };

            _activityRepositoryMock
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(activity);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Gig", result.Type);
            Assert.Equal(new DateTime(2026, 12, 1), result.Date);
        }
        [Fact]
        public async Task GetAllAsync_WhenNoActivities_ReturnsEmptyList()
        {
            // Arrange
            var filter = new ActivityFilter(null, null, null, null, null, null);

            _activityRepositoryMock
                .Setup(r => r.GetAllAsync(filter, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Activity>());

            // Act
            var result = await _service.GetAllAsync(filter);

            // Assert
            Assert.Empty(result);
        }
        [Fact]
        public async Task GetAllAsync_WhenActivitiesExist_ReturnsDtos()
        {
            // Arrange
            var filter = new ActivityFilter(
                null, null, null, null, null, null);

            var activities = new List<Activity>
    {
        new()
        {
            Id = 1,
            Date = new DateTime(2026, 12, 1),
            Type = "Gig"
        },
        new()
        {
            Id = 2,
            Date = new DateTime(2026, 12, 2),
            Type = "Rehearsal"
        }
    };

            _activityRepositoryMock
                .Setup(r => r.GetAllAsync(filter, It.IsAny<CancellationToken>()))
                .ReturnsAsync(activities);

            // Act
            var result = await _service.GetAllAsync(filter);

            // Assert
            Assert.Equal(2, result.Count);

            Assert.Equal(1, result[0].Id);
            Assert.Equal("Gig", result[0].Type);

            Assert.Equal(2, result[1].Id);
            Assert.Equal("Rehearsal", result[1].Type);
        }
        [Fact]
        public async Task CreateAsync_MissingDate_ThrowsValidationException()
        {
            // Arrange
            var request = new CreateActivityRequest
            {
                Date = null,
                Type = "Gig"
            };

            // Act + Assert
            var exception = await Assert.ThrowsAsync<RequestValidationException>(
                () => _service.CreateAsync(request));

            Assert.True(exception.Errors.ContainsKey("date"));

            _activityRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Activity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
        [Fact]
        public async Task CreateAsync_InvalidActivityType_ThrowsValidationException()
        {
            // Arrange
            var request = new CreateActivityRequest
            {
                Date = DateTime.Now,
                Type = "FelaktigTyp"
            };

            // Act + Assert
            var exception = await Assert.ThrowsAsync<RequestValidationException>(
                () => _service.CreateAsync(request));

            Assert.True(exception.Errors.ContainsKey("type"));

            _activityRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Activity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
        [Fact]
        public async Task CreateAsync_ResponsiblePersonDoesNotExist_ThrowsValidationException()
        {
            // Arrange
            var request = new CreateActivityRequest
            {
                Date = DateTime.Now,
                Type = "Gig",
                ResponsiblePersonId = 999
            };

            _personRepositoryMock
                .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Person?)null);

            // Act + Assert
            var exception = await Assert.ThrowsAsync<RequestValidationException>(
                () => _service.CreateAsync(request));

            Assert.True(exception.Errors.ContainsKey("responsiblePersonId"));

            _activityRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Activity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
        [Fact]
        public async Task CreateAsync_WithValidRequest_CreatesActivity()
        {
            // Arrange
            var request = new CreateActivityRequest
            {
                Date = new DateTime(2026, 12, 1),
                Type = "Gig"
            };

            Activity? savedActivity = null;

            _activityRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Activity>(), It.IsAny<CancellationToken>()))
                .Callback<Activity, CancellationToken>((activity, _) =>
                {
                    activity.Id = 1;
                    savedActivity = activity;
                })
                .ReturnsAsync(new Activity
                {
                    Id = 1,
                    Date = new DateTime(2026, 12, 1),
                    Type = "Gig"
                });

            _activityRepositoryMock
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Activity
                {
                    Id = 1,
                    Date = new DateTime(2026, 12, 1),
                    Type = "Gig"
                });

            // Act
            var result = await _service.CreateAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Gig", result.Type);

            Assert.NotNull(savedActivity);
            Assert.Equal("Gig", savedActivity.Type);

            _activityRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Activity>(), It.IsAny<CancellationToken>()),
                Times.Once);
        }

    }
}
