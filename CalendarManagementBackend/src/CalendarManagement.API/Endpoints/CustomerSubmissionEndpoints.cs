using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;

namespace CalendarManagement.API.Endpoints;

public static class CustomerSubmissionEndpoints
{
    public static IEndpointRouteBuilder MapCustomerSubmissionEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customer-submissions")
            .WithTags("Customer Submissions");

        group.MapGet("/{activityId:int}", async (
            int activityId,
            ICustomerSubmissionService service,
            CancellationToken ct) =>
        {
            var submissions = await service.GetByActivityAsync(
                activityId,
                ct);

            return Results.Ok(submissions);
        });

        group.MapPost("/", async (
            CreateCustomerSubmissionRequest request,
            ICustomerSubmissionService service,
            CancellationToken ct) =>
        {
            var submission = await service.CreateAsync(request, ct);

            return Results.Created($"/api/customer-submissions/{submission.Id}", submission);
        });
        group.MapPut("/{id:int}/approve", async (
    int id,
    ICustomerSubmissionService service,
    CancellationToken ct) =>
{
    await service.ApproveAsync(id, ct);

    return Results.NoContent();
});

        group.MapPut("/{id:int}/reject", async (
            int id,
            ICustomerSubmissionService service,
            CancellationToken ct) =>
        {
            await service.RejectAsync(id, ct);

            return Results.NoContent();
        });

        return app;
    }
}
