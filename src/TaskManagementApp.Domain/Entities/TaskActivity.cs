using TaskManagementApp.Domain.Common;

namespace TaskManagementApp.Domain.Entities;

public class TaskActivity : BaseEntity
{
    public int TaskItemId { get; set; }
    public TaskItem? TaskItem { get; set; }

    public int UserId { get; set; }
    public AppUser? User { get; set; }

    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}
