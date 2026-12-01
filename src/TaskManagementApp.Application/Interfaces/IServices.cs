using TaskManagementApp.Application.Common;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Domain.Enums;

namespace TaskManagementApp.Application.Interfaces;

public interface IPasswordHasherService
{
    string HashPassword(string password);
    bool VerifyPassword(string hashedPassword, string providedPassword);
}

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> GetTasksAsync(TaskFilterDto filter, int currentUserId, UserRole currentUserRole, CancellationToken ct = default);
    Task<ServiceResult<TaskDto>> GetTaskByIdAsync(int id, int currentUserId, UserRole currentUserRole, CancellationToken ct = default);
    Task<ServiceResult<TaskDto>> CreateTaskAsync(CreateTaskDto dto, int currentUserId, UserRole currentUserRole, CancellationToken ct = default);
    Task<ServiceResult<TaskDto>> UpdateTaskAsync(int id, UpdateTaskDto dto, int currentUserId, UserRole currentUserRole, CancellationToken ct = default);
    Task<ServiceResult<TaskDto>> UpdateTaskStatusAsync(int id, TaskItemStatus status, int currentUserId, UserRole currentUserRole, CancellationToken ct = default);
    Task<ServiceResult> DeleteTaskAsync(int id, int currentUserId, UserRole currentUserRole, CancellationToken ct = default);
    Task<ServiceResult<TaskActivityDto>> AddCommentAsync(int taskId, string comment, int currentUserId, UserRole currentUserRole, CancellationToken ct = default);
}

public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardAsync(int currentUserId, UserRole currentUserRole, CancellationToken ct = default);
}

public interface IAuthService
{
    Task<ServiceResult<UserDto>> AuthenticateAsync(string email, string password, CancellationToken ct = default);
    Task<ServiceResult<UserDto>> RegisterAsync(RegisterDto dto, CancellationToken ct = default);
    Task<UserDto?> GetByIdAsync(int userId, CancellationToken ct = default);
}

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<UserDto>> GetAssignableUsersAsync(CancellationToken ct = default);
    Task<ServiceResult<UserDto>> CreateUserAsync(CreateUserDto dto, CancellationToken ct = default);
    Task<ServiceResult<UserDto>> UpdateUserRoleAsync(int userId, UpdateUserRoleDto dto, int actingUserId, CancellationToken ct = default);
}
