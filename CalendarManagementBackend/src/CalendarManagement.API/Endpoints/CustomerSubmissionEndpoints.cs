using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.DTOs;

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

        return app;
    }
}