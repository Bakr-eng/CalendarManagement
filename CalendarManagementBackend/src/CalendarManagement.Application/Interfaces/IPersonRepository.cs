using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Interfaces;

public interface IPersonRepository
{
    Task<List<Person>> GetAllAsync(CancellationToken ct = default);
    Task<Person> AddAsync(Person person, CancellationToken ct = default);
    Task<Person?> GetByIdAsync(int id, CancellationToken ct = default);
}
