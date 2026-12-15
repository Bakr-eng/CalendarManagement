using CalendarManagement.Application.Interfaces;

namespace CalendarManagement.API.Endpoints;

public static class CustomerLinkEndpoints
{
    public static IEndpointRouteBuilder MapCustomerLinkEndpoints(this IEndpointRouteBuilder app)
    {
        // Bara Admin skapar, ser och stänger kundlänkar
        var group = app.MapGroup("/api/activities/{activityId:int}/customer-link")
            .WithTags("CustomerLink")
            .RequireAuthorization(Policies.AdminOnly);

        // GET – den giltiga länken, eller 204 om det inte finns någon
        group.MapGet("/", async (int activityId, ICustomerLinkService service, CancellationToken ct) =>
        {
            var link = await service.GetAsync(activityId, ct);
            return link is null ? Results.NoContent() : Results.Ok(link);
        });

        // POST – skapa ny länk (en gammal slutar fungera). 404 om aktiviteten inte finns.
        group.MapPost("/", async (int activityId, ICustomerLinkService service, CancellationToken ct) =>
        {
            var link = await service.CreateAsync(activityId, ct);
            return link is null ? Results.NotFound() : Results.Ok(link);
        });

        // DELETE – stäng länken direkt
        group.MapDelete("/", async (int activityId, ICustomerLinkService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(activityId, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
