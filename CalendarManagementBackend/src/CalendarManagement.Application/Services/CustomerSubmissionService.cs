using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Application.DTOs;
using CalendarManagement.Domain.Enums;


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
    public async Task<CustomerSubmissionDto> CreateAsync(
    CreateCustomerSubmissionRequest request,
    CancellationToken ct = default)
    {
        var submission = new CustomerSubmission
        {
            ActivityId = request.ActivityId,
            Section = request.Section,
            FieldKey = request.FieldKey,
            Value = request.Value,
            SubmittedAtUtc = DateTime.UtcNow
        };

        await repository.AddAsync(submission, ct);
        await repository.SaveChangesAsync(ct);

                return new CustomerSubmissionDto(
            submission.Id,
            submission.ActivityId,
            submission.Section,
            submission.FieldKey,
            submission.Value,
            submission.Status);
    }

    public async Task ApproveAsync(
        int id,
        CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public async Task RejectAsync(
        int id,
        CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}