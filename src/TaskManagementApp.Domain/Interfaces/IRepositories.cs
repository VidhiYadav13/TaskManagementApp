using TaskManagementApp.Domain.Entities;
using TaskManagementApp.Domain.Enums;

namespace TaskManagementApp.Domain.Interfaces;

public record TaskQueryFilter(
    string? SearchTerm = null,
    TaskItemStatus? Status = null,
    TaskPriority? Priority = null,
    TaskCategory? Category = null,
    int? AssignedToUserId = null,
    int? ScopeUserId = null);

public record DashboardStatsSummary(
    int TotalTasks,
    int TodoCount,
    int InProgressCount,
    int InReviewCount,
    int CompletedCount,
    int OverdueCount,
    int HighOrCriticalCount,
    decimal TotalEstimatedHours);

public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> GetFilteredAsync(TaskQueryFilter filter, CancellationToken ct = default);
    Task<TaskItem?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsDuplicateTitleAsync(string title, int? excludeTaskId = null, CancellationToken ct = default);
    Task<TaskItem> AddAsync(TaskItem task, CancellationToken ct = default);
    Task UpdateAsync(TaskItem task, CancellationToken ct = default);
    Task<bool> UpdateStatusViaStoredProcAsync(int taskId, TaskItemStatus status, CancellationToken ct = default);
    Task<bool> DeleteViaStoredProcAsync(int taskId, CancellationToken ct = default);
    Task<DashboardStatsSummary> GetDashboardStatsViaStoredProcAsync(int? scopeUserId = null, CancellationToken ct = default);
}

public interface IUserRepository
{
    Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAllAsync(CancellationToken ct = default);
    Task<AppUser> AddAsync(AppUser user, CancellationToken ct = default);
    Task UpdateAsync(AppUser user, CancellationToken ct = default);
}

public interface ITaskActivityRepository
{
    Task AddAsync(TaskActivity activity, CancellationToken ct = default);
    Task<IReadOnlyList<TaskActivity>> GetRecentForUserAsync(int? scopeUserId, int take = 8, CancellationToken ct = default);
}
