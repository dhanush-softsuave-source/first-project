using MonoToMicro.User.Domain.Entities;
using MonoToMicro.User.Domain.Enums;
using UserEntity = MonoToMicro.User.Domain.Entities.User;

namespace MonoToMicro.User.Application.Interfaces;

public interface IUserRepository
{
    Task<IReadOnlyList<UserEntity>> GetAllAsync(CancellationToken ct = default);
    Task<UserEntity?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<UserEntity?> GetByIdWithLoginsAsync(int id, CancellationToken ct = default);
    Task<UserEntity?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<UserEntity?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<UserEntity?> GetByEmailOrUsernameAsync(string emailOrUsername, CancellationToken ct = default);
    Task<IReadOnlyList<UserEntity>> SearchAsync(string? username, string? email, string? phoneNumber, CancellationToken ct = default);
    Task<bool> ExistsByEmailOrUsernameAsync(string email, string username, CancellationToken ct = default);
    Task<bool> ExistsByEmailExceptUserAsync(string email, int excludeUserId, CancellationToken ct = default);
    Task<UserEntity> AddAsync(UserEntity user, CancellationToken ct = default);
    Task UpdateAsync(UserEntity user, CancellationToken ct = default);
    Task DeleteAsync(UserEntity user, CancellationToken ct = default);

    Task AddTokenAsync(UserToken token, CancellationToken ct = default);
    Task<UserToken?> GetValidTokenAsync(int userId, UserTokenPurpose purpose, string tokenHash, CancellationToken ct = default);
    Task AddRefreshTokenAsync(RefreshToken token, CancellationToken ct = default);
    Task<RefreshToken?> GetRefreshTokenWithUserAsync(string tokenHash, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
