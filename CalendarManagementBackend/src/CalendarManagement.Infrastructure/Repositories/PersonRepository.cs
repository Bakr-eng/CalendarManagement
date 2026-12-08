using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Repositories;

public class PersonRepository(CalendarDbContext db) : IPersonRepository
{
    public async Task<List<Person>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Persons
            .AsNoTracking()
            .OrderBy(person => person.Name)
            .ToListAsync(ct);
    }

    public async Task<Person> AddAsync(Person person, CancellationToken ct = default)
    {
        db.Persons.Add(person);
        await db.SaveChangesAsync(ct);
        return person;
    }

    public async Task<Person?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await db.Persons.FindAsync([id], ct);
    }
}
