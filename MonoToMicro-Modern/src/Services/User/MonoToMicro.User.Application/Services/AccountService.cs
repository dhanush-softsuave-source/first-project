using System.Security.Cryptography;
using MonoToMicro.User.Application.DTOs;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Domain.Entities;
using MonoToMicro.User.Domain.Enums;
using MonoToMicro.User.Domain.Exceptions;

namespace MonoToMicro.User.Application.Services;

public class AccountService : IAccountService
{
    private readonly IUserRepository _repo;
    private readonly IPasswordService _passwords;
    private readonly IJwtTokenService _jwt;
    private readonly ISmsSender _sms;

    public AccountService(
        IUserRepository repo,
        IPasswordService passwords,
        IJwtTokenService jwt,
        ISmsSender sms)
    {
        _repo = repo;
        _passwords = passwords;
        _jwt = jwt;
        _sms = sms;
    }

    public async Task<AccountOverviewResponse> GetOverviewAsync(int userId, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdWithLoginsAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        return new AccountOverviewResponse(
            !string.IsNullOrEmpty(user.PasswordHash),
            user.PhoneNumber,
            user.PhoneNumberConfirmed,
            user.TwoFactorEnabled,
            user.ExternalLogins.Select(l => new ExternalLoginInfoDto(l.LoginProvider, l.ProviderKey)).ToList());
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        if (!_passwords.VerifyPassword(user, request.CurrentPassword))
            throw new UnauthorizedAccessException("Current password is incorrect.");

        user.PasswordHash = _passwords.HashPassword(user, request.NewPassword);
        await _repo.SaveChangesAsync(ct);
    }

    public async Task SetPasswordAsync(int userId, SetPasswordRequest request, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        if (!string.IsNullOrEmpty(user.PasswordHash))
            throw new InvalidOperationException("User already has a password. Use change-password instead.");

        user.PasswordHash = _passwords.HashPassword(user, request.NewPassword);
        await _repo.SaveChangesAsync(ct);
    }

    public async Task<string?> RequestPhoneVerificationAsync(
        int userId, AddPhoneNumberRequest request, bool includeDevCode, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

        await _repo.AddTokenAsync(new UserToken
        {
            UserId = user.Id,
            Purpose = UserTokenPurpose.PhoneVerification,
            TokenHash = _jwt.HashToken(code),
            TargetValue = request.PhoneNumber.Trim(),
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10)
        }, ct);

        await _sms.SendAsync(request.PhoneNumber.Trim(), $"Your security code is: {code}", ct);
        return includeDevCode ? code : null;
    }

    public async Task<bool> VerifyPhoneNumberAsync(int userId, VerifyPhoneNumberRequest request, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        var record = await _repo.GetValidTokenAsync(
            userId, UserTokenPurpose.PhoneVerification, _jwt.HashToken(request.Code.Trim()), ct);
        if (record is null || record.TargetValue != request.PhoneNumber.Trim())
            return false;

        record.UsedAtUtc = DateTime.UtcNow;
        user.PhoneNumber = request.PhoneNumber.Trim();
        user.PhoneNumberConfirmed = true;
        await _repo.SaveChangesAsync(ct);
        return true;
    }

    public async Task RemovePhoneNumberAsync(int userId, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        user.PhoneNumber = null;
        user.PhoneNumberConfirmed = false;
        await _repo.SaveChangesAsync(ct);
    }

    public async Task SetTwoFactorEnabledAsync(int userId, bool enabled, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        user.TwoFactorEnabled = enabled;
        await _repo.SaveChangesAsync(ct);
    }

    public async Task LinkExternalLoginAsync(int userId, LinkExternalLoginRequest request, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdWithLoginsAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        if (user.ExternalLogins.Any(l => l.LoginProvider == request.LoginProvider && l.ProviderKey == request.ProviderKey))
            return;

        user.ExternalLogins.Add(new UserExternalLogin
        {
            UserId = user.Id,
            LoginProvider = request.LoginProvider.Trim(),
            ProviderKey = request.ProviderKey.Trim()
        });
        await _repo.SaveChangesAsync(ct);
    }

    public async Task RemoveExternalLoginAsync(int userId, string provider, string providerKey, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdWithLoginsAsync(userId, ct) ?? throw new UserNotFoundException(userId);
        var login = user.ExternalLogins.FirstOrDefault(l => l.LoginProvider == provider && l.ProviderKey == providerKey);
        if (login is null) return;

        if (string.IsNullOrEmpty(user.PasswordHash) && user.ExternalLogins.Count <= 1)
            throw new InvalidOperationException("Cannot remove the only sign-in method.");

        user.ExternalLogins.Remove(login);
        await _repo.SaveChangesAsync(ct);
    }
}
