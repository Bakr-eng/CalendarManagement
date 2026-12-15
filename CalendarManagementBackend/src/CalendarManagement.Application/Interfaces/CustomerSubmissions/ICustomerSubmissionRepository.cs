using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Interfaces;

public interface ICustomerSubmissionRepository
{
    Task<List<CustomerSubmission>> GetByActivityAsync(
        int activityId,
        CancellationToken ct = default);

    Task AddAsync(
        CustomerSubmission submission,
        CancellationToken ct = default);

    Task SaveChangesAsync(
        CancellationToken ct = default);
    Task<CustomerSubmission?> GetByIdAsync(
    int id,
    CancellationToken ct = default);
}
