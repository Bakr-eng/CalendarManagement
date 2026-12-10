using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

public class ChecklistItemService(
    IChecklistItemRepository repository,
    IActivityRepository activityRepository)
    : IChecklistItemService
{
    public async Task<List<ChecklistItemDto>> GetByActivityIdAsync(
        int activityId,
        CancellationToken ct = default)
    {
        var items = await repository.GetByActivityIdAsync(activityId, ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<ChecklistItemDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await repository.GetByIdAsync(id, ct);
        return item is null ? null : ToDto(item);
    }

    public async Task<ChecklistItemDto> CreateAsync(
        CreateChecklistItemRequest request,
        CancellationToken ct = default)
    {
        var errors = new Dictionary<string, string[]>();

        ValidateText(errors, "section", request.Section, ChecklistItem.SectionMaxLength, "Sektion");
        ValidateText(errors, "text", request.Text, ChecklistItem.TextMaxLength, "Text");

        // Kontrollera aktiviteten här – annars blir det ett FK-fel (500) i databasen
        if (await activityRepository.GetByIdAsync(request.ActivityId, ct) is null)
        {
            errors["activityId"] = ["Aktiviteten finns inte."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        var item = new ChecklistItem
        {
            ActivityId = request.ActivityId,
            Section = request.Section!.Trim(),
            Text = request.Text!.Trim(),
            Completed = false
        };

        await repository.AddAsync(item, ct);
        await repository.SaveChangesAsync(ct);

        return ToDto(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await repository.GetByIdAsync(id, ct);
        if (item is null)
        {
            return false;
        }

        repository.Remove(item);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> UpdateCompletedAsync(int id, bool completed, CancellationToken ct = default)
    {
        var item = await repository.GetByIdAsync(id, ct);
        if (item is null)
        {
            return false;
        }

        item.Completed = completed;
        await repository.SaveChangesAsync(ct);
        return true;
    }

    // Inte tom och inte för lång
    private static void ValidateText(
        Dictionary<string, string[]> errors, string field, string? value, int maxLength, string label)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[field] = [$"{label} måste fyllas i."];
        }
        else if (value.Trim().Length > maxLength)
        {
            errors[field] = [$"{label} får vara högst {maxLength} tecken."];
        }
    }

    private static ChecklistItemDto ToDto(ChecklistItem item) =>
        new(item.Id, item.ActivityId, item.Section, item.Text, item.Completed);
}
