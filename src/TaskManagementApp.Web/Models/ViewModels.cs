using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Domain.Enums;

namespace TaskManagementApp.Web.Models;

public class DashboardViewModel
{
    public required DashboardStatsDto Stats { get; init; }
    public string UserName { get; init; } = string.Empty;
    public UserRole UserRole { get; init; }
}

public class TaskIndexViewModel
{
    public IReadOnlyList<TaskDto> Tasks { get; init; } = Array.Empty<TaskDto>();
    public IReadOnlyList<UserDto> AssignableUsers { get; init; } = Array.Empty<UserDto>();
    public TaskFilterDto Filter { get; init; } = new();
    public string ViewMode { get; init; } = "board";
    public UserRole CurrentUserRole { get; init; }
    public int CurrentUserId { get; init; }
}

public class TaskFormViewModel
{
    public int? TaskId { get; set; }
    public CreateTaskDto Task { get; set; } = new();
    public IReadOnlyList<UserDto> AssignableUsers { get; set; } = Array.Empty<UserDto>();
    public bool CanAssignToOthers { get; set; }
    public bool IsEdit => TaskId.HasValue;
}

public class TaskCardViewModel
{
    public required TaskDto Task { get; init; }
    public bool CanDelete { get; init; }
}

public class TaskDetailsViewModel
{
    public required TaskDto Task { get; init; }
    public AddTaskCommentDto NewComment { get; set; } = new();
    public UserRole CurrentUserRole { get; init; }
    public int CurrentUserId { get; init; }
    public bool CanDelete => CurrentUserRole is UserRole.Admin or UserRole.Manager;
}

public class UsersIndexViewModel
{
    public IReadOnlyList<UserDto> Users { get; init; } = Array.Empty<UserDto>();
    public CreateUserDto NewUser { get; set; } = new();
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
