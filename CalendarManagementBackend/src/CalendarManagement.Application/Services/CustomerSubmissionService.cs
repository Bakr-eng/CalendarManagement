using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;
using CalendarManagement.Domain.Enums;

namespace CalendarManagement.Application.Services;

public class CustomerSubmissionService(
    ICustomerSubmissionRepository repository,
    IInformationFieldRepository informationFieldRepository)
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
        var submission = await repository.GetByIdAsync(id, ct);

        if (submission is null)
        {
            throw new Exception(
                $"Submission {id} hittades inte.");
        }

        var field = await informationFieldRepository.GetByKeyAsync(
            submission.ActivityId,
            submission.Section,
            submission.FieldKey,
            ct);

        if (field is null)
        {
            field = new ActivityInformationField
            {
                ActivityId = submission.ActivityId,
                Section = submission.Section,
                FieldKey = submission.FieldKey,
                Value = submission.Value
            };

            await informationFieldRepository.AddAsync(field, ct);
        }
        else
        {
            field.Value = submission.Value;
        }

        await informationFieldRepository.SaveChangesAsync(ct);

        submission.Status = SubmissionStatus.Approved;

        await repository.SaveChangesAsync(ct);
    }

    public async Task RejectAsync(
        int id,
        CancellationToken ct = default)
    {
        var submission = await repository.GetByIdAsync(id, ct);

        if (submission is null)
        {
            throw new Exception(
                $"Submission {id} hittades inte.");
        }

        submission.Status = SubmissionStatus.Rejected;

        await repository.SaveChangesAsync(ct);
    }
}
