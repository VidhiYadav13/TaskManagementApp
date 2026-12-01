using TaskManagementApp.Application.Common;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Domain.Entities;
using TaskManagementApp.Domain.Enums;
using TaskManagementApp.Domain.Interfaces;

namespace TaskManagementApp.Application.Services;

public class AuthService : IAuthService
{
    private static readonly string[] AvatarPalette =
    [
        "#6366f1", "#0ea5e9", "#10b981", "#f59e0b", "#ec4899", "#8b5cf6", "#14b8a6"
    ];

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasher;

    public AuthService(IUserRepository userRepository, IPasswordHasherService passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<ServiceResult<UserDto>> AuthenticateAsync(string email, string password, CancellationToken ct = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, ct);

        if (user is null || !_passwordHasher.VerifyPassword(user.PasswordHash, password))
            return ServiceResult<UserDto>.Fail("Invalid email address or password.", statusCode: 401);

        if (!user.IsActive)
            return ServiceResult<UserDto>.Fail("Your account has been deactivated. Contact an administrator.", statusCode: 403);

        return ServiceResult<UserDto>.Ok(MapToDto(user));
    }

    public async Task<ServiceResult<UserDto>> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var existing = await _userRepository.GetByEmailAsync(normalizedEmail, ct);
        if (existing is not null)
            return ServiceResult<UserDto>.Fail("An account with this email address already exists.", nameof(dto.Email), 409);

        var color = AvatarPalette[Math.Abs(normalizedEmail.GetHashCode()) % AvatarPalette.Length];
        var user = new AppUser
        {
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.HashPassword(dto.Password),
            Role = UserRole.Member,
            JobTitle = string.IsNullOrWhiteSpace(dto.JobTitle) ? "Team Member" : dto.JobTitle.Trim(),
            AvatarColor = color,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _userRepository.AddAsync(user, ct);
        return ServiceResult<UserDto>.Ok(MapToDto(created), 201);
    }

    public async Task<UserDto?> GetByIdAsync(int userId, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);
        return user is null ? null : MapToDto(user);
    }

    internal static UserDto MapToDto(AppUser u) =>
        new(u.Id, u.FullName, u.Email, u.Role, u.JobTitle, u.AvatarColor, u.Initials, u.IsActive, u.CreatedAt);
}
