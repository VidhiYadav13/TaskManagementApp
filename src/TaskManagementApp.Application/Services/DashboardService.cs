using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Domain.Enums;
using TaskManagementApp.Domain.Interfaces;

namespace TaskManagementApp.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ITaskActivityRepository _activityRepository;

    public DashboardService(ITaskRepository taskRepository, ITaskActivityRepository activityRepository)
    {
        _taskRepository = taskRepository;
        _activityRepository = activityRepository;
    }

    public async Task<DashboardStatsDto> GetDashboardAsync(
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken ct = default)
    {
        int? scopeUserId = currentUserRole == UserRole.Member ? currentUserId : null;

        var summary = await _taskRepository.GetDashboardStatsViaStoredProcAsync(scopeUserId, ct);
        var tasks = await _taskRepository.GetFilteredAsync(new TaskQueryFilter(ScopeUserId: scopeUserId), ct);
        var activities = await _activityRepository.GetRecentForUserAsync(scopeUserId, 7, ct);

        var upcoming = tasks
            .Where(t => t.Status != TaskItemStatus.Completed)
            .OrderBy(t => t.DueDate)
            .Take(5)
            .Select(t => TaskService.MapToDto(t, false))
            .ToList();

        var recentActivityDtos = activities
            .Select(a => new TaskActivityDto(
                a.Id,
                a.Action,
                a.Details,
                a.User?.FullName ?? "System",
                a.User?.Initials ?? "SY",
                a.User?.AvatarColor ?? "#64748b",
                a.CreatedAt))
            .ToList();

        double completionRate = summary.TotalTasks > 0
            ? Math.Round((double)summary.CompletedCount / summary.TotalTasks * 100.0, 1)
            : 0.0;

        return new DashboardStatsDto(
            summary.TotalTasks,
            summary.TodoCount,
            summary.InProgressCount,
            summary.InReviewCount,
            summary.CompletedCount,
            summary.OverdueCount,
            summary.HighOrCriticalCount,
            summary.TotalEstimatedHours,
            completionRate,
            upcoming,
            recentActivityDtos);
    }
}
