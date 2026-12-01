using TaskManagementApp.Application.Common;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Domain.Entities;
using TaskManagementApp.Domain.Enums;
using TaskManagementApp.Domain.Interfaces;

namespace TaskManagementApp.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITaskActivityRepository _activityRepository;

    public TaskService(
        ITaskRepository taskRepository,
        IUserRepository userRepository,
        ITaskActivityRepository activityRepository)
    {
        _taskRepository = taskRepository;
        _userRepository = userRepository;
        _activityRepository = activityRepository;
    }

    public async Task<IReadOnlyList<TaskDto>> GetTasksAsync(
        TaskFilterDto filter,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken ct = default)
    {
        int? scopeUserId = currentUserRole == UserRole.Member ? currentUserId : null;

        var queryFilter = new TaskQueryFilter(
            SearchTerm: filter.SearchTerm?.Trim(),
            Status: filter.Status,
            Priority: filter.Priority,
            Category: filter.Category,
            AssignedToUserId: filter.AssignedToUserId,
            ScopeUserId: scopeUserId);

        var tasks = await _taskRepository.GetFilteredAsync(queryFilter, ct);
        return tasks.Select(t => MapToDto(t, includeActivities: false)).ToList();
    }

    public async Task<ServiceResult<TaskDto>> GetTaskByIdAsync(
        int id,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdWithDetailsAsync(id, ct);
        if (task is null)
            return ServiceResult<TaskDto>.Fail($"Task #{id} was not found.", statusCode: 404);

        if (!CanAccessTask(task, currentUserId, currentUserRole))
            return ServiceResult<TaskDto>.Fail("You do not have permission to view this task.", statusCode: 403);

        return ServiceResult<TaskDto>.Ok(MapToDto(task, includeActivities: true));
    }

    public async Task<ServiceResult<TaskDto>> CreateTaskAsync(
        CreateTaskDto dto,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken ct = default)
    {
        var trimmedTitle = dto.Title.Trim();

        if (dto.DueDate.Date < DateTime.Today)
        {
            return ServiceResult<TaskDto>.Fail(
                "Due date cannot be in the past. Please choose today or a future date.",
                nameof(dto.DueDate),
                400);
        }

        if (await _taskRepository.ExistsDuplicateTitleAsync(trimmedTitle, null, ct))
        {
            return ServiceResult<TaskDto>.Fail(
                $"A task titled '{trimmedTitle}' already exists. Please use a distinct title.",
                nameof(dto.Title),
                409);
        }

        int? assignedUserId = dto.AssignedToUserId;
        if (currentUserRole == UserRole.Member)
        {
            assignedUserId = currentUserId;
        }
        else if (assignedUserId.HasValue)
        {
            var assignee = await _userRepository.GetByIdAsync(assignedUserId.Value, ct);
            if (assignee is null || !assignee.IsActive)
                return ServiceResult<TaskDto>.Fail("Selected assignee does not exist or is inactive.", nameof(dto.AssignedToUserId), 400);
        }

        var task = new TaskItem
        {
            Title = trimmedTitle,
            Description = dto.Description?.Trim(),
            Status = dto.Status,
            Priority = dto.Priority,
            Category = dto.Category,
            DueDate = dto.DueDate.Date,
            EstimatedHours = dto.EstimatedHours,
            AssignedToUserId = assignedUserId,
            CreatedByUserId = currentUserId,
            CreatedAt = DateTime.UtcNow,
            CompletedAt = dto.Status == TaskItemStatus.Completed ? DateTime.UtcNow : null
        };

        var created = await _taskRepository.AddAsync(task, ct);

        await _activityRepository.AddAsync(new TaskActivity
        {
            TaskItemId = created.Id,
            UserId = currentUserId,
            Action = "Task Created",
            Details = $"Created '{created.Title}' with {created.Priority} priority due {created.DueDate:MMM dd, yyyy}.",
            CreatedAt = DateTime.UtcNow
        }, ct);

        var loaded = await _taskRepository.GetByIdWithDetailsAsync(created.Id, ct);
        return ServiceResult<TaskDto>.Ok(MapToDto(loaded!, includeActivities: true), 201);
    }

    public async Task<ServiceResult<TaskDto>> UpdateTaskAsync(
        int id,
        UpdateTaskDto dto,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdWithDetailsAsync(id, ct);
        if (task is null)
            return ServiceResult<TaskDto>.Fail($"Task #{id} was not found.", statusCode: 404);

        if (!CanModifyTask(task, currentUserId, currentUserRole))
            return ServiceResult<TaskDto>.Fail("You do not have permission to edit this task.", statusCode: 403);

        var trimmedTitle = dto.Title.Trim();

        if (dto.DueDate.Date < DateTime.Today && dto.DueDate.Date != task.DueDate.Date)
        {
            return ServiceResult<TaskDto>.Fail(
                "Due date cannot be moved to the past.",
                nameof(dto.DueDate),
                400);
        }

        if (await _taskRepository.ExistsDuplicateTitleAsync(trimmedTitle, id, ct))
        {
            return ServiceResult<TaskDto>.Fail(
                $"Another task titled '{trimmedTitle}' already exists.",
                nameof(dto.Title),
                409);
        }

        int? assignedUserId = dto.AssignedToUserId;
        if (currentUserRole == UserRole.Member)
        {
            assignedUserId = task.AssignedToUserId;
        }
        else if (assignedUserId.HasValue)
        {
            var assignee = await _userRepository.GetByIdAsync(assignedUserId.Value, ct);
            if (assignee is null || !assignee.IsActive)
                return ServiceResult<TaskDto>.Fail("Selected assignee does not exist or is inactive.", nameof(dto.AssignedToUserId), 400);
        }

        var previousStatus = task.Status;
        task.Title = trimmedTitle;
        task.Description = dto.Description?.Trim();
        task.Priority = dto.Priority;
        task.Category = dto.Category;
        task.Status = dto.Status;
        task.DueDate = dto.DueDate.Date;
        task.EstimatedHours = dto.EstimatedHours;
        task.AssignedToUserId = assignedUserId;
        task.UpdatedAt = DateTime.UtcNow;

        if (dto.Status == TaskItemStatus.Completed && previousStatus != TaskItemStatus.Completed)
            task.CompletedAt = DateTime.UtcNow;
        else if (dto.Status != TaskItemStatus.Completed)
            task.CompletedAt = null;

        await _taskRepository.UpdateAsync(task, ct);

        var statusNote = previousStatus != dto.Status
            ? $" Status changed from {previousStatus} to {dto.Status}."
            : string.Empty;

        await _activityRepository.AddAsync(new TaskActivity
        {
            TaskItemId = task.Id,
            UserId = currentUserId,
            Action = "Task Updated",
            Details = $"Updated task details.{statusNote}",
            CreatedAt = DateTime.UtcNow
        }, ct);

        var reloaded = await _taskRepository.GetByIdWithDetailsAsync(task.Id, ct);
        return ServiceResult<TaskDto>.Ok(MapToDto(reloaded!, includeActivities: true));
    }

    public async Task<ServiceResult<TaskDto>> UpdateTaskStatusAsync(
        int id,
        TaskItemStatus status,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdWithDetailsAsync(id, ct);
        if (task is null)
            return ServiceResult<TaskDto>.Fail($"Task #{id} was not found.", statusCode: 404);

        if (!CanModifyTask(task, currentUserId, currentUserRole))
            return ServiceResult<TaskDto>.Fail("You do not have permission to update this task's status.", statusCode: 403);

        if (task.Status == status)
            return ServiceResult<TaskDto>.Ok(MapToDto(task, includeActivities: true));

        var previousStatus = task.Status;
        var updated = await _taskRepository.UpdateStatusViaStoredProcAsync(id, status, ct);
        if (!updated)
            return ServiceResult<TaskDto>.Fail($"Task #{id} could not be updated.", statusCode: 404);

        await _activityRepository.AddAsync(new TaskActivity
        {
            TaskItemId = id,
            UserId = currentUserId,
            Action = "Status Changed",
            Details = $"Moved task from {FormatStatus(previousStatus)} to {FormatStatus(status)}.",
            CreatedAt = DateTime.UtcNow
        }, ct);

        var reloaded = await _taskRepository.GetByIdWithDetailsAsync(id, ct);
        return ServiceResult<TaskDto>.Ok(MapToDto(reloaded!, includeActivities: true));
    }

    public async Task<ServiceResult> DeleteTaskAsync(
        int id,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken ct = default)
    {
        if (currentUserRole == UserRole.Member)
        {
            return ServiceResult.Fail(
                "Only Managers and Administrators can delete tasks.",
                statusCode: 403);
        }

        var task = await _taskRepository.GetByIdWithDetailsAsync(id, ct);
        if (task is null)
            return ServiceResult.Fail($"Task #{id} was not found.", statusCode: 404);

        var deleted = await _taskRepository.DeleteViaStoredProcAsync(id, ct);
        return deleted
            ? ServiceResult.Ok(200)
            : ServiceResult.Fail($"Task #{id} could not be deleted.", statusCode: 404);
    }

    public async Task<ServiceResult<TaskActivityDto>> AddCommentAsync(
        int taskId,
        string comment,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(comment) || comment.Trim().Length < 2)
            return ServiceResult<TaskActivityDto>.Fail("Comment must be at least 2 characters.", "Comment", 400);

        var task = await _taskRepository.GetByIdWithDetailsAsync(taskId, ct);
        if (task is null)
            return ServiceResult<TaskActivityDto>.Fail($"Task #{taskId} was not found.", statusCode: 404);

        if (!CanAccessTask(task, currentUserId, currentUserRole))
            return ServiceResult<TaskActivityDto>.Fail("You do not have permission to comment on this task.", statusCode: 403);

        var user = await _userRepository.GetByIdAsync(currentUserId, ct);
        if (user is null)
            return ServiceResult<TaskActivityDto>.Fail("User not found.", statusCode: 401);

        var activity = new TaskActivity
        {
            TaskItemId = taskId,
            UserId = currentUserId,
            Action = "Comment",
            Details = comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _activityRepository.AddAsync(activity, ct);

        return ServiceResult<TaskActivityDto>.Ok(new TaskActivityDto(
            activity.Id,
            activity.Action,
            activity.Details,
            user.FullName,
            user.Initials,
            user.AvatarColor,
            activity.CreatedAt), 201);
    }

    private static bool CanAccessTask(TaskItem task, int userId, UserRole role)
    {
        if (role is UserRole.Admin or UserRole.Manager)
            return true;
        return task.AssignedToUserId == userId || task.CreatedByUserId == userId;
    }

    private static bool CanModifyTask(TaskItem task, int userId, UserRole role)
    {
        if (role is UserRole.Admin or UserRole.Manager)
            return true;
        return task.AssignedToUserId == userId || task.CreatedByUserId == userId;
    }

    internal static TaskDto MapToDto(TaskItem t, bool includeActivities)
    {
        var isOverdue = t.Status != TaskItemStatus.Completed && t.DueDate.Date < DateTime.Today;
        var activities = includeActivities
            ? t.Activities
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new TaskActivityDto(
                    a.Id,
                    a.Action,
                    a.Details,
                    a.User?.FullName ?? "System",
                    a.User?.Initials ?? "SY",
                    a.User?.AvatarColor ?? "#64748b",
                    a.CreatedAt))
                .ToList()
            : null;

        return new TaskDto(
            t.Id,
            t.Title,
            t.Description,
            t.Status,
            t.Priority,
            t.Category,
            t.DueDate,
            t.EstimatedHours,
            t.CreatedAt,
            t.UpdatedAt,
            t.CompletedAt,
            t.AssignedToUserId,
            t.AssignedToUser?.FullName,
            t.AssignedToUser?.Initials,
            t.AssignedToUser?.AvatarColor,
            t.CreatedByUserId,
            t.CreatedByUser?.FullName ?? "Unknown",
            isOverdue,
            activities);
    }

    private static string FormatStatus(TaskItemStatus status) => status switch
    {
        TaskItemStatus.Todo => "To Do",
        TaskItemStatus.InProgress => "In Progress",
        TaskItemStatus.InReview => "In Review",
        TaskItemStatus.Completed => "Completed",
        _ => status.ToString()
    };
}
