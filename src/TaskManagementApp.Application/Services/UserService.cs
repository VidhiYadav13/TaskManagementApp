using TaskManagementApp.Application.Common;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Domain.Entities;
using TaskManagementApp.Domain.Interfaces;

namespace TaskManagementApp.Application.Services;

public class UserService : IUserService
{
    private static readonly string[] AvatarPalette =
    [
        "#6366f1", "#0ea5e9", "#10b981", "#f59e0b", "#ec4899", "#8b5cf6"
    ];

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasher;

    public UserService(IUserRepository userRepository, IPasswordHasherService passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken ct = default)
    {
        var users = await _userRepository.GetAllAsync(ct);
        return users.Select(AuthService.MapToDto).ToList();
    }

    public async Task<IReadOnlyList<UserDto>> GetAssignableUsersAsync(CancellationToken ct = default)
    {
        var users = await _userRepository.GetAllAsync(ct);
        return users.Where(u => u.IsActive).Select(AuthService.MapToDto).ToList();
    }

    public async Task<ServiceResult<UserDto>> CreateUserAsync(CreateUserDto dto, CancellationToken ct = default)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        if (await _userRepository.GetByEmailAsync(normalizedEmail, ct) is not null)
            return ServiceResult<UserDto>.Fail("A user with this email address already exists.", nameof(dto.Email), 409);

        var user = new AppUser
        {
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.HashPassword(dto.Password),
            Role = dto.Role,
            JobTitle = string.IsNullOrWhiteSpace(dto.JobTitle) ? "Team Member" : dto.JobTitle.Trim(),
            AvatarColor = AvatarPalette[Math.Abs(normalizedEmail.GetHashCode()) % AvatarPalette.Length],
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _userRepository.AddAsync(user, ct);
        return ServiceResult<UserDto>.Ok(AuthService.MapToDto(created), 201);
    }

    public async Task<ServiceResult<UserDto>> UpdateUserRoleAsync(
        int userId,
        UpdateUserRoleDto dto,
        int actingUserId,
        CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);
        if (user is null)
            return ServiceResult<UserDto>.Fail($"User #{userId} not found.", statusCode: 404);

        if (user.Id == actingUserId && !dto.IsActive)
            return ServiceResult<UserDto>.Fail("You cannot deactivate your own account.", statusCode: 400);

        user.Role = dto.Role;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user, ct);
        return ServiceResult<UserDto>.Ok(AuthService.MapToDto(user));
    }
}
