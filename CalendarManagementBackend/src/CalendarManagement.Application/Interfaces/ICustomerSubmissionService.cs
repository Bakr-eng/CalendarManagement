using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Interfaces;

public interface ICustomerSubmissionService
{
    Task<List<CustomerSubmission>> GetByActivityAsync(
        int activityId,
        CancellationToken ct = default);

    Task AddAsync(
        CustomerSubmission submission,
        CancellationToken ct = default);
}