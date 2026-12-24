using MonoToMicro.User.Domain.Enums;

namespace MonoToMicro.User.Domain.Entities;

public class UserToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public UserTokenPurpose Purpose { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public string? TargetValue { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? UsedAtUtc { get; set; }
    public User? User { get; set; }

    public bool IsValid(DateTime utcNow) => UsedAtUtc == null && ExpiresAtUtc > utcNow;
}
