using Microsoft.EntityFrameworkCore;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Domain.Entities;
using MonoToMicro.User.Domain.Enums;
using MonoToMicro.User.Infrastructure.Persistence;
using UserEntity = MonoToMicro.User.Domain.Entities.User;

namespace MonoToMicro.User.Infrastructure.Repositories;

public class UserRepository(UserDbContext context) : IUserRepository
{
    public async Task<IReadOnlyList<UserEntity>> GetAllAsync(CancellationToken ct = default) =>
        await context.Users.AsNoTracking().OrderBy(u => u.Id).ToListAsync(ct);

    public async Task<UserEntity?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await context.Users.FindAsync([id], ct);

    public async Task<UserEntity?> GetByIdWithLoginsAsync(int id, CancellationToken ct = default) =>
        await context.Users.Include(u => u.ExternalLogins).FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<UserEntity?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        await context.Users.FirstOrDefaultAsync(u => u.Username == username, ct);

    public async Task<UserEntity?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<UserEntity?> GetByEmailOrUsernameAsync(string emailOrUsername, CancellationToken ct = default)
    {
        var normalized = emailOrUsername.ToLowerInvariant();
        return await context.Users.FirstOrDefaultAsync(
            u => u.Email == normalized || u.Username == emailOrUsername, ct);
    }

    public async Task<IReadOnlyList<UserEntity>> SearchAsync(
        string? username, string? email, string? phoneNumber, CancellationToken ct = default)
    {
        IQueryable<UserEntity> query = context.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(username)) query = query.Where(u => u.Username == username.Trim());
        if (!string.IsNullOrWhiteSpace(email)) query = query.Where(u => u.Email == email.Trim().ToLowerInvariant());
        if (!string.IsNullOrWhiteSpace(phoneNumber)) query = query.Where(u => u.PhoneNumber == phoneNumber.Trim());
        return await query.OrderBy(u => u.Id).ToListAsync(ct);
    }

    public async Task<bool> ExistsByEmailOrUsernameAsync(string email, string username, CancellationToken ct = default) =>
        await context.Users.AnyAsync(u => u.Email == email || u.Username == username, ct);

    public async Task<bool> ExistsByEmailExceptUserAsync(string email, int excludeUserId, CancellationToken ct = default) =>
        await context.Users.AnyAsync(u => u.Email == email && u.Id != excludeUserId, ct);

    public async Task<UserEntity> AddAsync(UserEntity user, CancellationToken ct = default)
    {
        context.Users.Add(user);
        await context.SaveChangesAsync(ct);
        return user;
    }

    public async Task UpdateAsync(UserEntity user, CancellationToken ct = default)
    {
        context.Users.Update(user);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(UserEntity user, CancellationToken ct = default)
    {
        context.Users.Remove(user);
        await context.SaveChangesAsync(ct);
    }

    public async Task AddTokenAsync(UserToken token, CancellationToken ct = default)
    {
        context.UserTokens.Add(token);
        await context.SaveChangesAsync(ct);
    }

    public async Task<UserToken?> GetValidTokenAsync(
        int userId, UserTokenPurpose purpose, string tokenHash, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return await context.UserTokens
            .Where(t => t.UserId == userId && t.Purpose == purpose && t.TokenHash == tokenHash && t.UsedAtUtc == null && t.ExpiresAtUtc > now)
            .OrderByDescending(t => t.ExpiresAtUtc)
            .FirstOrDefaultAsync(ct);
    }

    public async Task AddRefreshTokenAsync(RefreshToken token, CancellationToken ct = default)
    {
        context.RefreshTokens.Add(token);
        await context.SaveChangesAsync(ct);
    }

    public async Task<RefreshToken?> GetRefreshTokenWithUserAsync(string tokenHash, CancellationToken ct = default) =>
        await context.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
