namespace MonoToMicro.User.Domain.Enums;

public enum UserTokenPurpose
{
    EmailConfirmation = 1,
    PasswordReset = 2,
    PhoneVerification = 3,
    TwoFactorCode = 4
}
