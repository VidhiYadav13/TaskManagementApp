using TaskManagementApp.Domain.Common;
using TaskManagementApp.Domain.Enums;

namespace TaskManagementApp.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskCategory Category { get; set; } = TaskCategory.General;
    public DateTime DueDate { get; set; }
    public decimal EstimatedHours { get; set; } = 2m;
    public DateTime? CompletedAt { get; set; }

    public int? AssignedToUserId { get; set; }
    public AppUser? AssignedToUser { get; set; }

    public int CreatedByUserId { get; set; }
    public AppUser? CreatedByUser { get; set; }

    public ICollection<TaskActivity> Activities { get; set; } = new List<TaskActivity>();
}
