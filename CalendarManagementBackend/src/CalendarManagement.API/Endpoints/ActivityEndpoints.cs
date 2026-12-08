using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;

namespace CalendarManagement.API.Endpoints;

public static class ActivityEndpoints
{
    public static IEndpointRouteBuilder MapActivityEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/activities")
            .WithTags("Activities")
            .RequireAuthorization(Policies.Staff);

        group.MapGet("/", async (
            [AsParameters] ActivityFilter filter,
            IActivityService service,
            CancellationToken ct) =>
        {
            var activities = await service.GetAllAsync(filter, ct);

            return Results.Ok(activities);
        });

        group.MapGet("/{id:int}", async (
            int id,
            IActivityService service,
            CancellationToken ct) =>
        {
            var activity = await service.GetByIdAsync(id, ct);

            return activity is null
                ? Results.NotFound()
                : Results.Ok(activity);
        })
        .WithName("GetActivityById");


        group.MapGet("/{id:int}/pdf", async (
            int id,
            IActivityService activityService,
            IPdfExportService pdfService,
            IInformationFieldService informationFieldService,
            CancellationToken ct) =>
        {
            var activity = await activityService.GetByIdAsync(id, ct);

            if (activity is null)
            {
                return Results.NotFound();
            }

            var pdfSections = await informationFieldService.GetAllSectionsAsync(
                id, ct);

            var pdf = pdfService.GenerateActivityPdf(
                activity,
                pdfSections);

            return Results.File(
                pdf,
                "application/pdf",
                $"activity-{id}.pdf");
        });

        group.MapGet("/month/pdf", async (
    int year,
    int month,
    IActivityService activityService,
    IPdfExportService pdfService,
    CancellationToken ct) =>
{

    if (month is < 1 or > 12 || year is < 1 or > 9999)
    {
        return Results.BadRequest("Ogiltigt år eller månad.");
    }

    var activities = await activityService.GetAllAsync(
        new ActivityFilter(
            null,
            null,
            null,
            null,
            year,
            month),
        ct);

    var pdf = pdfService.GenerateMonthPdf(
        activities,
        year,
        month);

    return Results.File(
        pdf,
        "application/pdf",
        $"month-{year}-{month:D2}.pdf");
});

        group.MapPost("/", async (
            CreateActivityRequest request,
            IActivityService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateAsync(request, ct);

            return Results.CreatedAtRoute(
                "GetActivityById",
                new { id = created.Id },
                created);
        });

        return app;
    }
}