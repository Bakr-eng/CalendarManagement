using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Interfaces;

public interface ICustomerLinkRepository
{
    Task<bool> ActivityExistsAsync(int activityId, CancellationToken ct = default);
    Task<ActivityCustomerLink?> GetByActivityIdAsync(int activityId, CancellationToken ct = default);
    Task<ActivityCustomerLink?> GetByTokenAsync(string token, CancellationToken ct = default); // NY

    // Tar bort en eventuell gammal länk och sparar den nya
    Task ReplaceAsync(ActivityCustomerLink link, CancellationToken ct = default);

    Task<bool> DeleteByActivityIdAsync(int activityId, CancellationToken ct = default);
}
