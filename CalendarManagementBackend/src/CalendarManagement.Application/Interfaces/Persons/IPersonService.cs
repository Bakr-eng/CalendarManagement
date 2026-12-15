using CalendarManagement.Application.DTOs;

namespace CalendarManagement.Application.Interfaces;

public interface IPersonService
{
    Task<List<PersonDto>> GetAllAsync(CancellationToken ct = default);
    Task<PersonDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PersonDto> CreateAsync(CreatePersonRequest request, CancellationToken ct = default);
    Task<ResetPasswordResult?> ResetPasswordAsync(int personId, CancellationToken ct = default);
    Task<PersonDto?> UpdateAsync(int id, UpdatePersonRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, string? currentUserId, CancellationToken ct = default);
}
