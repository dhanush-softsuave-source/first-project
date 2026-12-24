using MonoToMicro.User.Application.DTOs;

namespace MonoToMicro.User.Application.Interfaces;

public interface IUserService
{
    Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken ct = default);
    Task<UserResponse> GetByIdAsync(int id, CancellationToken ct = default);
    Task<UserResponse> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<IReadOnlyList<UserResponse>> SearchAsync(string? username, string? email, string? phoneNumber, CancellationToken ct = default);
    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserResponse> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct = default);
    Task DeactivateAsync(int id, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
