using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Constants;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

public class ActivityService(
    IActivityRepository repository,
    IPersonRepository personRepository,
    ICustomerRepository customerRepository,
    ILocationRepository locationRepository) : IActivityService
{
    // Rimliga år för en kalender – skyddar också mot DateTime-fel (år 0 eller 9999 + 1)
    public const int MinYear = 1900;
    public const int MaxYear = 2100;

    public async Task<List<ActivityDto>> GetAllAsync(ActivityFilter filter, CancellationToken ct = default)
    {
        ValidateFilter(filter);

        var activities = await repository.GetAllAsync(filter, ct);
        return activities.Select(ToDto).ToList();
    }

    public async Task<ActivityDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var activity = await repository.GetByIdAsync(id, ct);
        return activity is null ? null : ToDto(activity);
    }

    public async Task<ActivityDto> CreateAsync(CreateActivityRequest request, CancellationToken ct = default)
    {
        var errors = new Dictionary<string, string[]>();

        if (!request.Date.HasValue)
        {
            errors["date"] = ["Datum måste anges."];
        }

        // Tillåtna typer finns i Domain/Constants/ActivityTypes.cs
        var activityType = ActivityTypes.All.FirstOrDefault(
            type => string.Equals(type, request.Type?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (activityType is null)
        {
            errors["type"] = ["Ogiltig aktivitetstyp."];
        }

        if (request.ResponsiblePersonId.HasValue &&
            await personRepository.GetByIdAsync(request.ResponsiblePersonId.Value, ct) is null)
        {
            errors["responsiblePersonId"] = ["Den valda personen finns inte."];
        }

        if (request.CustomerId.HasValue &&
            await customerRepository.GetByIdAsync(request.CustomerId.Value, ct) is null)
        {
            errors["customerId"] = ["Den valda kunden finns inte."];
        }

        if (request.LocationId.HasValue &&
            await locationRepository.GetByIdAsync(request.LocationId.Value, ct) is null)
        {
            errors["locationId"] = ["Den valda platsen finns inte."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        var activity = new Activity
        {
            Date = request.Date!.Value,
            Type = activityType!,
            ResponsiblePersonId = request.ResponsiblePersonId,
            CustomerId = request.CustomerId,
            LocationId = request.LocationId
        };

        await repository.AddAsync(activity, ct);

        // Hämta aktiviteten igen, med person, kund och plats, så att svaret innehåller namnen
        var saved = await repository.GetByIdAsync(activity.Id, ct);
        return ToDto(saved ?? activity);
    }

    public async Task<ActivityDto?> UpdateAsync(
        int id,
        CreateActivityRequest request,
        CancellationToken ct = default)
    {
        // Kontrollera att aktiviteten finns
        var existing = await repository.GetByIdAsync(id, ct);

        if (existing is null)
            return null;

        var errors = new Dictionary<string, string[]>();

        // Validera datum
        if (!request.Date.HasValue)
        {
            errors["date"] = ["Datum måste anges."];
        }

        // Validera aktivitetstyp
        var activityType = ActivityTypes.All.FirstOrDefault(
            type => string.Equals(
                type,
                request.Type?.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (activityType is null)
        {
            errors["type"] = ["Ogiltig aktivitetstyp."];
        }

        // Validera ansvarig person
        if (request.ResponsiblePersonId.HasValue &&
            await personRepository.GetByIdAsync(
                request.ResponsiblePersonId.Value, ct) is null)
        {
            errors["responsiblePersonId"] =
                ["Den valda personen finns inte."];
        }

        // Validera kund
        if (request.CustomerId.HasValue &&
            await customerRepository.GetByIdAsync(
                request.CustomerId.Value, ct) is null)
        {
            errors["customerId"] =
                ["Den valda kunden finns inte."];
        }

        // Validera plats
        if (request.LocationId.HasValue &&
            await locationRepository.GetByIdAsync(
                request.LocationId.Value, ct) is null)
        {
            errors["locationId"] =
                ["Den valda platsen finns inte."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        // Skapa uppdaterade värden
        var activity = new Activity
        {
            Id = id,
            Date = request.Date!.Value,
            Type = activityType!,
            ResponsiblePersonId = request.ResponsiblePersonId,
            CustomerId = request.CustomerId,
            LocationId = request.LocationId
        };

        // Spara ändringarna
        var updated = await repository.UpdateAsync(activity, ct);

        if (!updated)
            return null;

        // Hämta aktiviteten med tillhörande namn
        var saved = await repository.GetByIdAsync(id, ct);

        return saved is null ? null : ToDto(saved);
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken ct = default)
    {
        return await repository.DeleteAsync(id, ct);
    }

    // month utan year är otydligt (december vilket år?) -> 400 i stället för att gissa
    private static void ValidateFilter(ActivityFilter filter)
    {
        var errors = new Dictionary<string, string[]>();

        if (filter.Year is < MinYear or > MaxYear)
        {
            errors["year"] = [$"År måste vara mellan {MinYear} och {MaxYear}."];
        }

        if (filter.Month is < 1 or > 12)
        {
            errors["month"] = ["Månad måste vara mellan 1 och 12."];
        }
        else if (filter.Month.HasValue && !filter.Year.HasValue)
        {
            errors["year"] = ["År måste anges när månad anges."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private static ActivityDto ToDto(Activity activity) // Konverterar en Activity entity till en ActivityDto
    {
        return new ActivityDto
        {
            Id = activity.Id,
            Date = activity.Date,
            Type = activity.Type,
            ResponsiblePersonId = activity.ResponsiblePersonId,
            ResponsiblePersonName = activity.ResponsiblePerson?.Name,
            CustomerId = activity.CustomerId,
            CustomerName = activity.Customer?.Name,
            LocationId = activity.LocationId,
            LocationName = activity.Location?.Name,
            LocationCity = activity.Location?.City
        };
    }
}
