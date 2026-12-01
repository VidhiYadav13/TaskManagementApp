using System.ComponentModel.DataAnnotations;
using TaskManagementApp.Application.Validation;
using TaskManagementApp.Domain.Enums;

namespace TaskManagementApp.Application.DTOs;

public record TaskActivityDto(
    int Id,
    string Action,
    string Details,
    string UserName,
    string UserInitials,
    string UserAvatarColor,
    DateTime CreatedAt);

public record TaskDto(
    int Id,
    string Title,
    string? Description,
    TaskItemStatus Status,
    TaskPriority Priority,
    TaskCategory Category,
    DateTime DueDate,
    decimal EstimatedHours,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? CompletedAt,
    int? AssignedToUserId,
    string? AssignedToName,
    string? AssignedToInitials,
    string? AssignedToAvatarColor,
    int CreatedByUserId,
    string CreatedByName,
    bool IsOverdue,
    IReadOnlyList<TaskActivityDto>? Activities = null);

public class CreateTaskDto
{
    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Task title must be between 3 and 120 characters.")]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Priority is required.")]
    [Display(Name = "Priority")]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public TaskCategory Category { get; set; } = TaskCategory.Engineering;

    [Required(ErrorMessage = "Status is required.")]
    [Display(Name = "Initial Status")]
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;

    [Required(ErrorMessage = "Due date is required.")]
    [DataType(DataType.Date)]
    [NotInPastDate]
    [Display(Name = "Due Date")]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(3);

    [Range(0.5, 500, ErrorMessage = "Estimated hours must be between 0.5 and 500.")]
    [Display(Name = "Estimated Hours")]
    public decimal EstimatedHours { get; set; } = 4m;

    [Display(Name = "Assign To")]
    public int? AssignedToUserId { get; set; }
}

public class UpdateTaskDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Task title must be between 3 and 120 characters.")]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Priority is required.")]
    [Display(Name = "Priority")]
    public TaskPriority Priority { get; set; }

    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public TaskCategory Category { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [Display(Name = "Status")]
    public TaskItemStatus Status { get; set; }

    [Required(ErrorMessage = "Due date is required.")]
    [DataType(DataType.Date)]
    [NotInPastDate]
    [Display(Name = "Due Date")]
    public DateTime DueDate { get; set; }

    [Range(0.5, 500, ErrorMessage = "Estimated hours must be between 0.5 and 500.")]
    [Display(Name = "Estimated Hours")]
    public decimal EstimatedHours { get; set; }

    [Display(Name = "Assign To")]
    public int? AssignedToUserId { get; set; }
}

public class UpdateTaskStatusDto
{
    [Required]
    public TaskItemStatus Status { get; set; }
}

public class AddTaskCommentDto
{
    [Required(ErrorMessage = "Comment cannot be empty.")]
    [StringLength(500, MinimumLength = 2, ErrorMessage = "Comment must be between 2 and 500 characters.")]
    public string Comment { get; set; } = string.Empty;
}

public class TaskFilterDto
{
    public string? SearchTerm { get; set; }
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public TaskCategory? Category { get; set; }
    public int? AssignedToUserId { get; set; }
}

public record DashboardStatsDto(
    int TotalTasks,
    int TodoCount,
    int InProgressCount,
    int InReviewCount,
    int CompletedCount,
    int OverdueCount,
    int HighOrCriticalCount,
    decimal TotalEstimatedHours,
    double CompletionRatePercent,
    IReadOnlyList<TaskDto> UpcomingTasks,
    IReadOnlyList<TaskActivityDto> RecentActivities);
