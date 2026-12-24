namespace MonoToMicro.User.Application.DTOs;

public record UserResponse(
    int Id,
    string Username,
    string Email,
    bool EmailConfirmed,
    string FullName,
    string? PhoneNumber,
    bool PhoneNumberConfirmed,
    bool TwoFactorEnabled,
    string Role,
    bool ManageStoreAllowed,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateUserRequest(
    string Username, 
    string Email, 
    string FullName, 
    string Password
);

public record UpdateUserRequest(
    string FullName, 
    string Email
);
