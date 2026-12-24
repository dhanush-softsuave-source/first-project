namespace MonoToMicro.User.Domain.Entities;

public class UserExternalLogin
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string LoginProvider { get; set; } = string.Empty;
    public string ProviderKey { get; set; } = string.Empty;
    public User? User { get; set; }
}
