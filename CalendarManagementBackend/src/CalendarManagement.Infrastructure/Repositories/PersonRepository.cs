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

    public async Task UpdateAsync(Person person, CancellationToken ct = default)
    {
        // Personen hämtades med GetByIdAsync och följs av EF – spara bara ändringarna
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        // Båda stegen eller inget
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        // 1. Aktiviteter där personen var ansvarig blir "saknar ansvarig"
        //    (samma som när en kund eller plats tas bort)
        await db.Activities
            .Where(a => a.ResponsiblePersonId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.ResponsiblePersonId, (int?)null), ct);

        // 2. Ta bort personen
        var deletedRows = await db.Persons
            .Where(p => p.Id == id)
            .ExecuteDeleteAsync(ct);

        await transaction.CommitAsync(ct);
        return deletedRows > 0;
    }
}
