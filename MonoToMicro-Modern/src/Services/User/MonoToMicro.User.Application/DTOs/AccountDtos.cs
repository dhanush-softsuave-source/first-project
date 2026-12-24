namespace MonoToMicro.User.Application.DTOs;

public record ExternalLoginInfoDto(string LoginProvider, string ProviderKey);
public record AccountOverviewResponse(
    bool HasPassword,
    string? PhoneNumber,
    bool PhoneNumberConfirmed,
    bool TwoFactorEnabled,
    IReadOnlyList<ExternalLoginInfoDto> Logins);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
public record SetPasswordRequest(string NewPassword);
public record AddPhoneNumberRequest(string PhoneNumber);
public record VerifyPhoneNumberRequest(string PhoneNumber, string Code);
public record LinkExternalLoginRequest(string LoginProvider, string ProviderKey);
