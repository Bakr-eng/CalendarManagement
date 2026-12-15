using CalendarManagement.Application.DTOs;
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
    Task<CustomerSubmissionDto> CreateAsync(
    CreateCustomerSubmissionRequest request,
    CancellationToken ct = default);
    Task ApproveAsync(
          int id,
          CancellationToken ct = default);

    Task RejectAsync(
         int id,
         CancellationToken ct = default);
}
