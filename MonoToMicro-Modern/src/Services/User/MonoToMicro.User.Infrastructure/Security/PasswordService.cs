using Microsoft.AspNetCore.Identity;
using MonoToMicro.User.Application.Interfaces;
using UserEntity = MonoToMicro.User.Domain.Entities.User;

namespace MonoToMicro.User.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<UserEntity> _hasher = new();

    public string HashPassword(UserEntity user, string password) =>
        _hasher.HashPassword(user, password);

    public bool VerifyPassword(UserEntity user, string password)
    {
        if (string.IsNullOrEmpty(user.PasswordHash)) return false;
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
