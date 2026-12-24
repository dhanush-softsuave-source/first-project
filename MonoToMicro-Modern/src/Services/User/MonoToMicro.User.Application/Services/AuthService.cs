using System.Security.Cryptography;
using MonoToMicro.User.Application.DTOs;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Domain.Entities;
using MonoToMicro.User.Domain.Enums;
using MonoToMicro.User.Domain.Exceptions;
using UserEntity = MonoToMicro.User.Domain.Entities.User;

namespace MonoToMicro.User.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;
    private readonly IPasswordService _passwords;
    private readonly IJwtTokenService _jwt;
    private readonly IEmailSender _email;
    private readonly ISmsSender _sms;

    public AuthService(
        IUserRepository repo,
        IPasswordService passwords,
        IJwtTokenService jwt,
        IEmailSender email,
        ISmsSender sms)
    {
        _repo = repo;
        _passwords = passwords;
        _jwt = jwt;
        _email = email;
        _sms = sms;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, bool includeDevToken, CancellationToken ct = default)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _repo.ExistsByEmailOrUsernameAsync(email, username, ct))
            throw new InvalidOperationException("A user with the same email or username already exists.");

        var user = new UserEntity
        {
            Username = username,
            Email = email,
            FullName = request.FullName.Trim(),
            Role = "Customer"
        };
        user.PasswordHash = _passwords.HashPassword(user, request.Password);
        user = await _repo.AddAsync(user, ct);

        var rawToken = _jwt.GenerateSecureToken();
        await _repo.AddTokenAsync(new UserToken
        {
            UserId = user.Id,
            Purpose = UserTokenPurpose.EmailConfirmation,
            TokenHash = _jwt.HashToken(rawToken),
            ExpiresAtUtc = DateTime.UtcNow.AddHours(24)
        }, ct);

        await _email.SendAsync(user.Email, "Confirm your account",
            $"Use this confirmation token: <b>{rawToken}</b>", ct);

        return new RegisterResponse(
            user.Id, user.Email,
            "Account created. Please confirm your email.",
            includeDevToken ? rawToken : null);
    }

    public async Task<bool> ConfirmEmailAsync(int userId, string token, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(userId, ct);
        if (user is null) return false;

        var record = await _repo.GetValidTokenAsync(
            userId, UserTokenPurpose.EmailConfirmation, _jwt.HashToken(token), ct);
        if (record is null) return false;

        record.UsedAtUtc = DateTime.UtcNow;
        user.EmailConfirmed = true;
        await _repo.SaveChangesAsync(ct);
        return true;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _repo.GetByEmailOrUsernameAsync(request.EmailOrUsername.Trim(), ct);
        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException("Invalid credentials.");

        if (user.IsLockedOut(DateTime.UtcNow))
            throw new InvalidOperationException($"Account locked until {user.LockoutEndUtc:O}.");

        if (!_passwords.VerifyPassword(user, request.Password))
        {
            user.RegisterFailedLogin();
            await _repo.SaveChangesAsync(ct);
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        user.ResetLockout();
        await _repo.SaveChangesAsync(ct);

        if (user.TwoFactorEnabled)
            return new LoginResponse(true, null, null, null, user.Id, "Two-factor code required.");

        return await IssueTokensAsync(user, ct);
    }

    public async Task<LoginResponse> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var record = await _repo.GetRefreshTokenWithUserAsync(_jwt.HashToken(refreshToken), ct);
        if (record is null || record.User is null || !record.IsActive(DateTime.UtcNow) || !record.User.IsActive)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        record.RevokedAtUtc = DateTime.UtcNow;
        return await IssueTokensAsync(record.User, ct);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        var record = await _repo.GetRefreshTokenWithUserAsync(_jwt.HashToken(refreshToken), ct);
        if (record is null) return;

        record.RevokedAtUtc = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);
    }

    public async Task<string?> ForgotPasswordAsync(
        ForgotPasswordRequest request, bool includeDevToken, CancellationToken ct = default)
    {
        var user = await _repo.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null || !user.IsActive)
            return null;

        var rawToken = _jwt.GenerateSecureToken();
        await _repo.AddTokenAsync(new UserToken
        {
            UserId = user.Id,
            Purpose = UserTokenPurpose.PasswordReset,
            TokenHash = _jwt.HashToken(rawToken),
            ExpiresAtUtc = DateTime.UtcNow.AddHours(1)
        }, ct);

        await _email.SendAsync(user.Email, "Reset your password",
            $"Use this password reset token: <b>{rawToken}</b>", ct);

        return includeDevToken ? rawToken : null;
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var user = await _repo.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null) return false;

        var record = await _repo.GetValidTokenAsync(
            user.Id, UserTokenPurpose.PasswordReset, _jwt.HashToken(request.Token), ct);
        if (record is null) return false;

        record.UsedAtUtc = DateTime.UtcNow;
        user.PasswordHash = _passwords.HashPassword(user, request.NewPassword);
        user.ResetLockout();
        await _repo.SaveChangesAsync(ct);
        return true;
    }

    public async Task<string?> SendTwoFactorCodeAsync(
        SendTwoFactorCodeRequest request, bool includeDevCode, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(request.UserId, ct) ?? throw new UserNotFoundException(request.UserId);
        var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

        await _repo.AddTokenAsync(new UserToken
        {
            UserId = user.Id,
            Purpose = UserTokenPurpose.TwoFactorCode,
            TokenHash = _jwt.HashToken(code),
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10)
        }, ct);

        if (string.Equals(request.Channel, "Sms", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(user.PhoneNumber))
            await _sms.SendAsync(user.PhoneNumber, $"Your verification code is: {code}", ct);
        else
            await _email.SendAsync(user.Email, "Your verification code", $"Code: <b>{code}</b>", ct);

        return includeDevCode ? code : null;
    }

    public async Task<LoginResponse> VerifyTwoFactorAsync(VerifyTwoFactorRequest request, CancellationToken ct = default)
    {
        var user = await _repo.GetByIdAsync(request.UserId, ct) ?? throw new UserNotFoundException(request.UserId);
        var record = await _repo.GetValidTokenAsync(
            user.Id, UserTokenPurpose.TwoFactorCode, _jwt.HashToken(request.Code.Trim()), ct);
        if (record is null)
            throw new UnauthorizedAccessException("Invalid or expired verification code.");

        record.UsedAtUtc = DateTime.UtcNow;
        return await IssueTokensAsync(user, ct);
    }

    private async Task<LoginResponse> IssueTokensAsync(UserEntity user, CancellationToken ct)
    {
        var (accessToken, expiresAt) = _jwt.GenerateAccessToken(user);
        var rawRefresh = _jwt.GenerateSecureToken();

        await _repo.AddRefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = _jwt.HashToken(rawRefresh),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7)
        }, ct);

        return new LoginResponse(false, accessToken, rawRefresh, expiresAt, user.Id);
    }
}
