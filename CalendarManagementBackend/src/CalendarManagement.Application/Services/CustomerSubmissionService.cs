using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

public class CustomerSubmissionService(
    ICustomerSubmissionRepository repository)
    : ICustomerSubmissionService
{
    public Task<List<CustomerSubmission>> GetByActivityAsync(
        int activityId,
        CancellationToken ct = default)
    {
        return repository.GetByActivityAsync(
            activityId,
            ct);
    }

    public async Task AddAsync(
        CustomerSubmission submission,
        CancellationToken ct = default)
    {
        await repository.AddAsync(
            submission,
            ct);

        await repository.SaveChangesAsync(
            ct);
    }
}