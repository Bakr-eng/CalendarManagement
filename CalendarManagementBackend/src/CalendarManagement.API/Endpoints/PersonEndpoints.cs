using System.Security.Claims;
using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;

namespace CalendarManagement.API.Endpoints;

public static class PersonEndpoints
{
    public static IEndpointRouteBuilder MapPersonEndpoints(this IEndpointRouteBuilder app)
    {
        // Läsa: Admin och Employee. Skapa, ändra, ta bort och återställa lösenord: bara Admin.
        var group = app.MapGroup("/api/persons")
            .WithTags("Persons")
            .RequireAuthorization(Policies.Staff);

        // GET /api/persons – alla inloggade (används t.ex. i rullistan "Ansvarig person")
        group.MapGet("/", async (IPersonService service, CancellationToken ct) =>
            Results.Ok(await service.GetAllAsync(ct)));

        // GET /api/persons/5 – alla inloggade
        group.MapGet("/{id:int}", async (int id, IPersonService service, CancellationToken ct) =>
        {
            var person = await service.GetByIdAsync(id, ct);
            return person is null ? Results.NotFound() : Results.Ok(person);
        })
        .WithName("GetPersonById");

        // POST /api/persons – bara Admin skapar gäster och personal
        group.MapPost("/", async (CreatePersonRequest request, IPersonService service, CancellationToken ct) =>
        {
            var created = await service.CreateAsync(request, ct);
            return Results.CreatedAtRoute("GetPersonById", new { id = created.Id }, created);
        })
        .RequireAuthorization(Policies.AdminOnly);

        // PUT /api/persons/5 – bara Admin. Ändrar namn, och e-post för personal.
        group.MapPut("/{id:int}", async (
            int id, UpdatePersonRequest request, IPersonService service, CancellationToken ct) =>
        {
            var updated = await service.UpdateAsync(id, request, ct);
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        })
        .RequireAuthorization(Policies.AdminOnly);

        // DELETE /api/persons/5 – bara Admin. Tar också bort kontot om det är personal.
        group.MapDelete("/{id:int}", async (
            int id, ClaimsPrincipal user, IPersonService service, CancellationToken ct) =>
        {
            // Id på den som är inloggad – används för att stoppa att man tar bort sig själv
            var currentUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            var deleted = await service.DeleteAsync(id, currentUserId, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization(Policies.AdminOnly);

        // POST /api/persons/5/reset-password – bara Admin
        // Svarar med det nya tillfälliga lösenordet EN gång.
        group.MapPost("/{id:int}/reset-password", async (
            int id, IPersonService service, HttpContext context, CancellationToken ct) =>
        {
            var result = await service.ResetPasswordAsync(id, ct);

            // Svaret innehåller ett lösenord – webbläsaren får inte spara det i sin cache
            context.Response.Headers.CacheControl = "no-store";

            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .RequireAuthorization(Policies.AdminOnly);

        return app;
    }
}
