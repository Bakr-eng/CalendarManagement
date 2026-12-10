using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;

namespace CalendarManagement.API.Endpoints;

public static class ChecklistItemEndpoints
{
    public static void MapChecklistItemEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/checklists")
            .WithTags("Checklist")
            .RequireAuthorization(Policies.Staff);

        // GET /api/checklists/activity/12
        group.MapGet("/activity/{activityId:int}", async (
            int activityId, IChecklistItemService service, CancellationToken ct) =>
            Results.Ok(await service.GetByActivityIdAsync(activityId, ct)));

        // GET /api/checklists/5 – behövs för CreatedAtRoute nedan
        group.MapGet("/{id:int}", async (int id, IChecklistItemService service, CancellationToken ct) =>
        {
            var item = await service.GetByIdAsync(id, ct);
            return item is null ? Results.NotFound() : Results.Ok(item);
        }).WithName("GetChecklistItemById");

        // POST /api/checklists – valideringsfel blir 400 via ValidationExceptionHandler
        group.MapPost("/", async (
            CreateChecklistItemRequest request, IChecklistItemService service, CancellationToken ct) =>
        {
            var created = await service.CreateAsync(request, ct);
            return Results.CreatedAtRoute("GetChecklistItemById", new { id = created.Id }, created);
        });

        // DELETE /api/checklists/5 – 404 om punkten inte finns
        group.MapDelete("/{id:int}", async (int id, IChecklistItemService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        // PUT /api/checklists/5/completed?completed=true – 404 om punkten inte finns
        group.MapPut("/{id:int}/completed", async (
            int id, bool completed, IChecklistItemService service, CancellationToken ct) =>
        {
            var updated = await service.UpdateCompletedAsync(id, completed, ct);
            return updated ? Results.NoContent() : Results.NotFound();
        });
    }
}
