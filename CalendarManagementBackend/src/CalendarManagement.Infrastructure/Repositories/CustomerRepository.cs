using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagement.Infrastructure.Repositories;

public class CustomerRepository(CalendarDbContext db) : ICustomerRepository
{
    public Task<List<Customer>> GetAllAsync(CancellationToken ct = default) =>
        db.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

    public Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<Customer?> GetByAppUserIdAsync(
        string appUserId,
        CancellationToken ct = default) =>
        db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.AppUserId == appUserId, ct);

    public async Task AddAsync(Customer customer, CancellationToken ct = default)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Customer customer, CancellationToken ct = default)
    {
        db.Customers.Update(customer);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var deletedRows = await db.Customers
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync(ct);

        return deletedRows > 0;
    }
}