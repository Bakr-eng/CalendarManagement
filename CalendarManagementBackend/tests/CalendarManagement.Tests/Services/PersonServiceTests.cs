using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Domain.Entities;
using Moq;

namespace CalendarManagement.Tests.Services;

public class PersonServiceTests
{
    private readonly Mock<IPersonRepository> _repositoryMock;
    private readonly Mock<IAccountService> _accountServiceMock;

    private readonly PersonService _service;

    public PersonServiceTests()
    {
        _repositoryMock = new Mock<IPersonRepository>();
        _accountServiceMock = new Mock<IAccountService>();

        _service = new PersonService(
            _repositoryMock.Object,
            _accountServiceMock.Object);
    }
    [Fact]
    public async Task GetByIdAsync_WhenPersonDoesNotExist_ReturnsNull()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Person?)null);

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public async Task GetAllAsync_WhenNoPersonsExist_ReturnsEmptyList()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Person>());

        _accountServiceMock
            .Setup(a => a.GetManyAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, AccountInfo>());

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }
    [Fact]
    public async Task GetByIdAsync_WhenPersonExists_ReturnsDto()
    {
        // Arrange
        var person = new Person
        {
            Id = 1,
            Name = "Joel",
            AppUserId = null
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(person);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Joel", result.Name);
    }
    [Fact]
    public async Task CreateAsync_EmptyName_ThrowsValidationException()
    {
        // Arrange
        var request = new CreatePersonRequest(
            "",
            false,
            null,
            null,
            null);

        // Act + Assert
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.CreateAsync(request));

        Assert.True(exception.Errors.ContainsKey("name"));

        _repositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<Person>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
    [Fact]
    public async Task GetAllAsync_WhenPersonsExist_ReturnsDtos()
    {
        // Arrange
        var persons = new List<Person>
    {
        new Person
        {
            Id = 1,
            Name = "Joel"
        },
        new Person
        {
            Id = 2,
            Name = "Bakr"
        }
    };

        _repositoryMock
            .Setup(r => r.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(persons);

        _accountServiceMock
            .Setup(a => a.GetManyAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, AccountInfo>());

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Joel", result[0].Name);
        Assert.Equal("Bakr", result[1].Name);
    }
    [Fact]
    public async Task ResetPasswordAsync_WhenPersonDoesNotExist_ReturnsNull()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Person?)null);

        // Act
        var result = await _service.ResetPasswordAsync(999);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public async Task ResetPasswordAsync_WhenPersonHasNoAccount_ReturnsNull()
    {
        // Arrange
        var person = new Person
        {
            Id = 1,
            Name = "Joel",
            AppUserId = null
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(person);

        // Act
        var result = await _service.ResetPasswordAsync(1);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public async Task ResetPasswordAsync_WhenPasswordIsReset_ReturnsNewPassword()
    {
        // Arrange
        var person = new Person
        {
            Id = 1,
            Name = "Joel",
            AppUserId = "user-123"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(person);

        _accountServiceMock
            .Setup(a => a.ResetPasswordAsync(
                "user-123",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync("NewPassword123!");

        // Act
        var result = await _service.ResetPasswordAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("NewPassword123!", result.TemporaryPassword);
    }


    // ---------updateAsync tests---------

    [Fact]
    public async Task UpdateAsync_PersonDoesNotExist_ReturnsNull()
    {
        // Arrange
        SetupPerson(null);

        // Act
        var result = await _service.UpdateAsync(999, new UpdatePersonRequest("Anna"));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_EmptyName_ThrowsValidationException()
    {
        // Arrange
        SetupPerson(new Person { Id = 1, Name = "Anna" });

        // Act + Assert
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.UpdateAsync(1, new UpdatePersonRequest("  ")));

        Assert.True(exception.Errors.ContainsKey("name"));
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Person>(), It.IsAny<CancellationToken>()), Times.Never);
    }

  

    [Fact]
    public async Task UpdateAsync_StaffEmailAlreadyUsed_ThrowsValidationExceptionAndSavesNothing()
    {
        // Arrange
        SetupPerson(new Person { Id = 1, Name = "Anna", AppUserId = "user-1" });

        _accountServiceMock
            .Setup(a => a.UpdateAsync("user-1", "upptagen@test.se", "Anna", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, string[]>
            {
                ["email"] = ["E-posten används redan av ett annat konto."]
            });

        // Act + Assert
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.UpdateAsync(1, new UpdatePersonRequest("Anna", "upptagen@test.se")));

        Assert.True(exception.Errors.ContainsKey("email"));
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Person>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_Staff_UpdatesAccountAndPerson()
    {
        // Arrange
        var person = new Person { Id = 1, Name = "Anna", AppUserId = "user-1" };
        SetupPerson(person);
        SetupNoAccounts();

        _accountServiceMock
            .Setup(a => a.UpdateAsync("user-1", "ny@test.se", "Anna Svensson", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, string[]>());

        // Act
        var result = await _service.UpdateAsync(1, new UpdatePersonRequest("Anna Svensson", " ny@test.se "));

        // Assert
        Assert.NotNull(result);
        _accountServiceMock.Verify(
            a => a.UpdateAsync("user-1", "ny@test.se", "Anna Svensson", It.IsAny<CancellationToken>()),
            Times.Once);
        _repositoryMock.Verify(r => r.UpdateAsync(person, It.IsAny<CancellationToken>()), Times.Once);
    }

    // -------deleteAsync tests--------

    [Fact]
    public async Task DeleteAsync_PersonDoesNotExist_ReturnsFalse()
    {
        // Arrange
        SetupPerson(null);

        // Act
        var result = await _service.DeleteAsync(999, currentUserId: "admin-1");

        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_OwnAccount_ThrowsValidationException()
    {
        // Arrange
        SetupPerson(new Person { Id = 1, Name = "Admin", AppUserId = "admin-1" });

        // Act + Assert
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.DeleteAsync(1, currentUserId: "admin-1"));

        Assert.True(exception.Errors.ContainsKey("person"));
        _accountServiceMock.Verify(a => a.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_Staff_DeletesAccountAndPerson()
    {
        // Arrange
        SetupPerson(new Person { Id = 1, Name = "Anna", AppUserId = "user-1" });
        _repositoryMock.Setup(r => r.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(1, currentUserId: "admin-1");

        // Assert
        Assert.True(result);
        _accountServiceMock.Verify(a => a.DeleteAsync("user-1", It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(r => r.DeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

   

    // ---------- Hjälpmetoder ----------

    private void SetupPerson(Person? person)
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(person);
    }

    private void SetupNoAccounts()
    {
        _accountServiceMock
            .Setup(a => a.GetManyAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, AccountInfo>());
    }
}
