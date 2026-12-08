using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;

namespace CalendarManagement.API.Endpoints;

public static class InformationFieldEndpoints
{
    public static IEndpointRouteBuilder MapInformationFieldEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(
            "/api/activities/{activityId:int}/information-fields")
            .WithTags("Information Fields")
            .RequireAuthorization(Policies.Staff);

        // Ingen try/catch: ogiltig sektion eller fält kastar RequestValidationException
        // i servicen, och ValidationExceptionHandler svarar 400 automatiskt.

        group.MapGet("/{section}", async (
            int activityId,
            string section,
            IInformationFieldService service,
            CancellationToken ct) =>
        {
            var fields = await service.GetSectionAsync(
                activityId, section, ct);

            return fields is null
                ? Results.NotFound()
                : Results.Ok(fields);
        });

        group.MapPut("/{section}/{fieldKey}", async (
            int activityId,
            string section,
            string fieldKey,
            SaveInformationFieldRequest request,
            IInformationFieldService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveFieldAsync(
                activityId,
                section,
                fieldKey,
                request,
                ct);

            return result is null
                ? Results.NotFound()
                : Results.Ok(result);
        });

        return app;
    }
}
