using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarManagement.Tests.Services
{
    public class ChecklistItemServiceTests
    {
        private readonly Mock<IChecklistItemRepository> _repositoryMock;
        private readonly ChecklistItemService _service;

        public ChecklistItemServiceTests()
        {
            _repositoryMock = new Mock<IChecklistItemRepository>();

            _service = new ChecklistItemService(
                _repositoryMock.Object);
        }
        [Fact]
        public async Task GetByActivityIdAsync_WhenNoItemsExist_ReturnsEmptyList()
        {
            // Arrange
            _repositoryMock
                .Setup(r => r.GetByActivityIdAsync(
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ChecklistItem>());

            // Act
            var result = await _service.GetByActivityIdAsync(1);

            // Assert
            Assert.Empty(result);
        }
        [Fact]
        public async Task GetByActivityIdAsync_WhenItemsExist_ReturnsItems()
        {
            // Arrange
            var items = new List<ChecklistItem>
    {
        new ChecklistItem
        {
            Id = 1,
            ActivityId = 1,
            Text = "Testpunkt 1",
            Completed = false
        },
        new ChecklistItem
        {
            Id = 2,
            ActivityId = 1,
            Text = "Testpunkt 2",
            Completed = true
        }
    };

            _repositoryMock
                .Setup(r => r.GetByActivityIdAsync(
                    1,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(items);

            // Act
            var result = await _service.GetByActivityIdAsync(1);

            // Assert
            Assert.Equal(2, result.Count);

            Assert.Equal(1, result[0].Id);
            Assert.Equal("Testpunkt 1", result[0].Text);

            Assert.Equal(2, result[1].Id);
            Assert.Equal("Testpunkt 2", result[1].Text);
        }
        [Fact]
        public async Task AddAsync_CallsRepositoryAndSaveChanges()
        {
            // Arrange
            var item = new ChecklistItem
            {
                ActivityId = 1,
                Section = "Teknik",
                Text = "Kontrollera ljud",
                Completed = false
            };

            // Act
            await _service.AddAsync(item);

            // Assert
            _repositoryMock.Verify(
                r => r.AddAsync(item, It.IsAny<CancellationToken>()),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }
        [Fact]
        public async Task DeleteAsync_CallsRepositoryAndSaveChanges()
        {
            // Arrange
            var id = 1;

            // Act
            await _service.DeleteAsync(id);

            // Assert
            _repositoryMock.Verify(
                r => r.DeleteAsync(id, It.IsAny<CancellationToken>()),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }
        [Fact]
        public async Task UpdateCompletedAsync_CallsRepositoryAndSaveChanges()
        {
            // Arrange
            var id = 1;
            var completed = true;

            // Act
            await _service.UpdateCompletedAsync(id, completed);

            // Assert
            _repositoryMock.Verify(
                r => r.UpdateCompletedAsync(
                    id,
                    completed,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

    }
}
