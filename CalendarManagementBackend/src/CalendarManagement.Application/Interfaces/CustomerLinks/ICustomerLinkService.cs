using CalendarManagement.Application.DTOs;

namespace CalendarManagement.Application.Interfaces;

public interface ICustomerLinkService
{
    // null = ingen giltig länk (finns inte eller har gått ut)
    Task<CustomerLinkDto?> GetAsync(int activityId, CancellationToken ct = default);

    // null = aktiviteten finns inte
    Task<CustomerLinkDto?> CreateAsync(int activityId, CancellationToken ct = default);

    // false = det fanns ingen länk
    Task<bool> DeleteAsync(int activityId, CancellationToken ct = default);
}
