namespace MonoToMicro.User.Application.DTOs;

public record RegisterRequest(
    string Username, 
    string Email, 
    string FullName, 
    string Password
);
public record RegisterResponse(
    int UserId, 
    string Email, 
    string Message, 
    string? DevConfirmationToken = null
);
public record LoginRequest(
    string EmailOrUsername, 
    string Password
);
public record LoginResponse(
    bool RequiresTwoFactor,
    string? AccessToken,
    string? RefreshToken,
    DateTime? ExpiresAtUtc,
    int? UserId,
    string? Message = null);

public record RefreshTokenRequest(string RefreshToken);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string Token, string NewPassword);
public record SendTwoFactorCodeRequest(int UserId, string Channel);
public record VerifyTwoFactorRequest(int UserId, string Code);
