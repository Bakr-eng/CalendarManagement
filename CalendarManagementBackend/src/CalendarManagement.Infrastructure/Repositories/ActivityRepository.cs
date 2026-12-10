using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CalendarManagement.Infrastructure.Repositories;

public class ActivityRepository(CalendarDbContext db, IAttachmentStorage storage, ILogger<ActivityRepository> logger)
    : IActivityRepository
{
    public async Task<List<Activity>> GetAllAsync(ActivityFilter filter, CancellationToken ct = default)
    {
        IQueryable<Activity> query = db.Activities
            .Include(a => a.ResponsiblePerson)
            .Include(a => a.Customer)
            .Include(a => a.Location)
            .AsNoTracking();

        if (filter.CustomerId.HasValue)
        {
            query = query.Where(a => a.CustomerId == filter.CustomerId);
        }

        if (filter.LocationId.HasValue)
        {
            query = query.Where(a => a.LocationId == filter.LocationId);
        }

        if (filter.ResponsiblePersonId.HasValue)
        {
            query = query.Where(a => a.ResponsiblePersonId == filter.ResponsiblePersonId);
        }

        // År, eller år + månad, som ett datumintervall: start <= Date < end.
        // Då kan SQL Server använda indexet på Date. Med a.Date.Year == 2026
        // måste den räkna ut YEAR() för varje rad i hela tabellen.
        // (ActivityService har redan kontrollerat att month bara skickas med year.)
        if (filter.Year.HasValue)
        {
            var start = filter.Month.HasValue
                ? new DateTime(filter.Year.Value, filter.Month.Value, 1) // t.ex. 2026-12-01
                : new DateTime(filter.Year.Value, 1, 1);                // t.ex. 2026-01-01

            var end = filter.Month.HasValue
                ? start.AddMonths(1)  // 2027-01-01
                : start.AddYears(1);  // 2027-01-01

            query = query.Where(a => a.Date >= start && a.Date < end);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search)) // Om sökfältet inte är tomt, filtrera på sökord
        {
            var search = filter.Search.Trim();

            query = query.Where(a =>
                a.Type.Contains(search) ||
                (a.Customer != null && a.Customer.Name.Contains(search)) ||
                (a.Location != null && (a.Location.Name.Contains(search) || a.Location.City.Contains(search))) ||
                (a.ResponsiblePerson != null && a.ResponsiblePerson.Name.Contains(search)));
        }

        return await query
            .OrderBy(a => a.Date)
            .ToListAsync(ct);
    }

    public async Task<Activity?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await db.Activities
            .Include(a => a.ResponsiblePerson)
            .Include(a => a.Customer)
            .Include(a => a.Location)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<Activity> AddAsync(Activity activity, CancellationToken ct = default)
    {
        db.Activities.Add(activity);
        await db.SaveChangesAsync(ct);
        return activity;
    }
    public async Task<bool> UpdateAsync(
    Activity activity,
    CancellationToken ct = default)
    {
        var existing = await db.Activities.FindAsync(
            [activity.Id], ct);

        if (existing is null)
            return false;

        existing.Date = activity.Date;
        existing.Type = activity.Type;
        existing.ResponsiblePersonId = activity.ResponsiblePersonId;
        existing.CustomerId = activity.CustomerId;
        existing.LocationId = activity.LocationId;

        await db.SaveChangesAsync(ct);

        return true;
    }
    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken ct = default)
    {
        var activity = await db.Activities.FindAsync([id], ct);

        if (activity is null)
            return false;

        // Hämta data som tillhör aktiviteten
        var checklistItems = await db.ChecklistItems
            .Where(c => c.ActivityId == id)
            .ToListAsync(ct);

        var informationFields = await db.ActivityInformationFields
            .Where(f => f.ActivityId == id)
            .ToListAsync(ct);

        var attachments = await db.ActivityAttachments
            .Where(a => a.ActivityId == id)
            .ToListAsync(ct);

        var customerSubmissions = await db.CustomerSubmissions
            .Where(s => s.ActivityId == id)
            .ToListAsync(ct);

        // Ta bort kopplade databasposter först
        db.ChecklistItems.RemoveRange(checklistItems);
        db.ActivityInformationFields.RemoveRange(informationFields);
        db.ActivityAttachments.RemoveRange(attachments);
        db.CustomerSubmissions.RemoveRange(customerSubmissions);

        // Ta bort aktiviteten sist
        db.Activities.Remove(activity);

        await db.SaveChangesAsync(ct);

        foreach (var attachment in attachments)
        {
            try
            {
                await storage.DeleteAsync(
                    attachment.StoredFileName,
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Kunde inte radera bilaga {AttachmentId} från disk.",
                    attachment.Id);
            }
        }


        return true;
    }

}
