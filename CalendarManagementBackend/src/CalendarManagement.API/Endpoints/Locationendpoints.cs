using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;

namespace CalendarManagement.API.Endpoints
{
    public static class LocationEndpoints
    {
        public static void MapLocationEndpoints(this IEndpointRouteBuilder app)
        {
            // Läsa: Admin och Employee. Ändra: bara Admin.
            var group = app.MapGroup("/api/locations")
                .WithTags("Locations")
                .RequireAuthorization(Policies.Staff);

            group.MapGet("/", async (ILocationService service, CancellationToken ct) =>
                Results.Ok(await service.GetAllAsync(ct)));

            group.MapGet("/{id:int}", async (int id, ILocationService service, CancellationToken ct) =>
            {
                var location = await service.GetByIdAsync(id, ct);
                return location is null ? Results.NotFound() : Results.Ok(location);
            }).WithName("GetLocationById");

            group.MapPost("/", async (CreateLocationRequest request, ILocationService service, CancellationToken ct) =>
            {
                var created = await service.CreateAsync(request, ct);
                return Results.CreatedAtRoute("GetLocationById", new { id = created.Id }, created);
            }).RequireAuthorization(Policies.AdminOnly);

            group.MapPut("/{id:int}", async (int id, UpdateLocationRequest request, ILocationService service, CancellationToken ct) =>
            {
                var updated = await service.UpdateAsync(id, request, ct);
                return updated is null ? Results.NotFound() : Results.Ok(updated);
            }).RequireAuthorization(Policies.AdminOnly);

            group.MapDelete("/{id:int}", async (int id, ILocationService service, CancellationToken ct) =>
            {
                var deleted = await service.DeleteAsync(id, ct);
                return deleted ? Results.NoContent() : Results.NotFound();
            }).RequireAuthorization(Policies.AdminOnly);
        }
    }
}