using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;

namespace CalendarManagement.API.Endpoints;

public static class SavedInformationEndpoints
{
    public static IEndpointRouteBuilder MapSavedInformationEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/saved-information")
            .WithTags("Saved Information")
            .RequireAuthorization(Policies.Staff);

        // GET /api/saved-information?section=Hotell&query=Grand
        group.MapGet("/", async (
            string section,
            string? query,
            ISavedInformationService service,
            CancellationToken ct) =>
        {
            try
            {
                var entries = await service.SearchAsync(
                    section, query, ct);

                return (IResult)Results.Ok(entries);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new
                {
                    message = ex.Message
                });
            }
        });

        // POST /api/saved-information
        group.MapPost("/", async (
            SaveSavedInformationRequest request,
            ISavedInformationService service,
            CancellationToken ct) =>
        {
            try
            {
                var saved = await service.SaveAsync(
                    request, ct);

                return (IResult)Results.Ok(saved);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new
                {
                    message = ex.Message
                });
            }
        });

        return app;
    }
}
