using MonoToMicro.User.Application.DTOs;
using UserEntity = MonoToMicro.User.Domain.Entities.User;

namespace MonoToMicro.User.Application.Interfaces;

public interface IPasswordService
{
    string HashPassword(UserEntity user, string password);
    bool VerifyPassword(UserEntity user, string password);
}

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(UserEntity user);
    string GenerateSecureToken();
    string HashToken(string rawToken);
}

public interface IEmailSender
{
    Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default);
}

public interface ISmsSender
{
    Task SendAsync(string phoneNumber, string message, CancellationToken ct = default);
}

public interface IAuthService
{
    Task<RegisterResponse> RegisterAsync(RegisterRequest request, bool includeDevToken, CancellationToken ct = default);
    Task<bool> ConfirmEmailAsync(int userId, string token, CancellationToken ct = default);
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<LoginResponse> RefreshAsync(string refreshToken, CancellationToken ct = default);
    Task LogoutAsync(string refreshToken, CancellationToken ct = default);
    Task<string?> ForgotPasswordAsync(ForgotPasswordRequest request, bool includeDevToken, CancellationToken ct = default);
    Task<bool> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default);
    Task<string?> SendTwoFactorCodeAsync(SendTwoFactorCodeRequest request, bool includeDevCode, CancellationToken ct = default);
    Task<LoginResponse> VerifyTwoFactorAsync(VerifyTwoFactorRequest request, CancellationToken ct = default);
}

public interface IAccountService
{
    Task<AccountOverviewResponse> GetOverviewAsync(int userId, CancellationToken ct = default);
    Task ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default);
    Task SetPasswordAsync(int userId, SetPasswordRequest request, CancellationToken ct = default);
    Task<string?> RequestPhoneVerificationAsync(int userId, AddPhoneNumberRequest request, bool includeDevCode, CancellationToken ct = default);
    Task<bool> VerifyPhoneNumberAsync(int userId, VerifyPhoneNumberRequest request, CancellationToken ct = default);
    Task RemovePhoneNumberAsync(int userId, CancellationToken ct = default);
    Task SetTwoFactorEnabledAsync(int userId, bool enabled, CancellationToken ct = default);
    Task LinkExternalLoginAsync(int userId, LinkExternalLoginRequest request, CancellationToken ct = default);
    Task RemoveExternalLoginAsync(int userId, string provider, string providerKey, CancellationToken ct = default);
}
