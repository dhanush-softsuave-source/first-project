namespace MonoToMicro.User.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public int AccessFailedCount { get; set; }
    public DateTime? LockoutEndUtc { get; set; }
    public string Role { get; set; } = "Customer";
    public bool ManageStoreAllowed { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<UserExternalLogin> ExternalLogins { get; set; } = [];
    public List<UserToken> Tokens { get; set; } = [];
    public List<RefreshToken> RefreshTokens { get; set; } = [];

    public bool IsLockedOut(DateTime utcNow) =>
        LockoutEndUtc.HasValue && LockoutEndUtc.Value > utcNow;

    public void UpdateProfile(string fullName, string email)
    {
        if (!string.Equals(Email, email, StringComparison.OrdinalIgnoreCase))
            EmailConfirmed = false;

        FullName = fullName;
        Email = email;
    }

    public void RegisterFailedLogin(int maxAttempts = 5, int lockoutMinutes = 15)
    {
        AccessFailedCount++;
        if (AccessFailedCount >= maxAttempts)
        {
            LockoutEndUtc = DateTime.UtcNow.AddMinutes(lockoutMinutes);
            AccessFailedCount = 0;
        }
    }

    public void ResetLockout()
    {
        AccessFailedCount = 0;
        LockoutEndUtc = null;
    }

    public void Deactivate() => IsActive = false;
}
