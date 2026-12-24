using MonoToMicro.User.Application.DTOs;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Domain.Exceptions;
using UserEntity = MonoToMicro.User.Domain.Entities.User;

namespace MonoToMicro.User.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;

    public UserService(IUserRepository userRepository, IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
    }

    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken ct = default) =>
        (await _userRepository.GetAllAsync(ct)).Select(ToResponse).ToList();

    public async Task<UserResponse> GetByIdAsync(int id, CancellationToken ct = default) =>
        ToResponse(await _userRepository.GetByIdAsync(id, ct) ?? throw new UserNotFoundException(id));

    public async Task<UserResponse> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByUsernameAsync(username.Trim(), ct)
            ?? throw new KeyNotFoundException($"User '{username}' not found.");
        return ToResponse(user);
    }

    public async Task<IReadOnlyList<UserResponse>> SearchAsync(
        string? username, string? email, string? phoneNumber, CancellationToken ct = default) =>
        (await _userRepository.SearchAsync(username, email, phoneNumber, ct)).Select(ToResponse).ToList();

    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.ExistsByEmailOrUsernameAsync(email, username, ct))
            throw new InvalidOperationException("A user with the same email or username already exists.");

        var user = new UserEntity
        {
            Username = username,
            Email = email,
            FullName = request.FullName.Trim()
        };
        user.PasswordHash = _passwordService.HashPassword(user, request.Password);

        return ToResponse(await _userRepository.AddAsync(user, ct));
    }

    public async Task<UserResponse> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct) ?? throw new UserNotFoundException(id);
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.ExistsByEmailExceptUserAsync(email, id, ct))
            throw new InvalidOperationException("Another user with the same email already exists.");

        user.UpdateProfile(request.FullName.Trim(), email);
        await _userRepository.UpdateAsync(user, ct);
        return ToResponse(user);
    }

    public async Task DeactivateAsync(int id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct) ?? throw new UserNotFoundException(id);
        user.Deactivate();
        await _userRepository.UpdateAsync(user, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct) ?? throw new UserNotFoundException(id);
        await _userRepository.DeleteAsync(user, ct);
    }

    internal static UserResponse ToResponse(UserEntity u) =>
        new(u.Id, u.Username, u.Email, u.EmailConfirmed, u.FullName,
            u.PhoneNumber, u.PhoneNumberConfirmed, u.TwoFactorEnabled,
            u.Role, u.ManageStoreAllowed, u.IsActive, u.CreatedAtUtc);
}
