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

        return app;
    }
}