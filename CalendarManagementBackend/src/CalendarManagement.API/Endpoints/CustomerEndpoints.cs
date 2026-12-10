using System.Security.Claims;
using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Constants;

namespace CalendarManagement.API.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        // Läsa: Admin och Employee. Ändra: bara Admin.
        var group = app.MapGroup("/api/customers")
            .WithTags("Customers")
            .RequireAuthorization(Policies.Staff);

        // Listan – personnummer alltid maskerat
        group.MapGet("/", async (ICustomerService service, CancellationToken ct) =>
            Results.Ok(await service.GetAllAsync(ct)));

        // Detaljer – hela personnumret bara för Admin (GDPR: bara den som behöver det)
        group.MapGet("/{id:int}", async (
            int id, ClaimsPrincipal user, ICustomerService service, CancellationToken ct) =>
        {
            var showFullIdentityNumber = user.IsInRole(Roles.Admin);
            var customer = await service.GetByIdAsync(id, showFullIdentityNumber, ct);
            return customer is null ? Results.NotFound() : Results.Ok(customer);
        }).WithName("GetCustomerById");

        group.MapPost("/", async (CreateCustomerRequest request, ICustomerService service, CancellationToken ct) =>
        {
            var created = await service.CreateAsync(request, ct);
            return Results.CreatedAtRoute("GetCustomerById", new { id = created.Id }, created);
        }).RequireAuthorization(Policies.AdminOnly);

        group.MapPut("/{id:int}", async (int id, UpdateCustomerRequest request, ICustomerService service, CancellationToken ct) =>
        {
            var updated = await service.UpdateAsync(id, request, ct);
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        }).RequireAuthorization(Policies.AdminOnly);

        group.MapDelete("/{id:int}", async (int id, ICustomerService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).RequireAuthorization(Policies.AdminOnly);

        group.MapGet("/me", async (
    ClaimsPrincipal user,
    ICustomerService service,
    CancellationToken ct) =>
{
    var appUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(appUserId))
    {
        return Results.Unauthorized();
    }

    var customer = await service.GetByAppUserIdAsync(appUserId, ct);

    return customer is null
        ? Results.NotFound()
        : Results.Ok(customer);
});

group.MapGet("/me/activities", async (
    ClaimsPrincipal user,
    ICustomerService customerService,
    IActivityService activityService,
    CancellationToken ct) =>
{
    var appUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(appUserId))
    {
        return Results.Unauthorized();
    }

    var customer = await customerService.GetByAppUserIdAsync(appUserId, ct);

    if (customer is null)
    {
        return Results.NotFound();
    }

    var activities = await activityService.GetAllAsync(
        new ActivityFilter(
            null,
            customer.Id,
            null,
            null,
            null,
            null),
        ct);

    return Results.Ok(activities);
});
    
    }
}
