namespace TaskManagementApp.Domain.Enums;

public enum UserRole
{
    Member = 1,
    Manager = 2,
    Admin = 3
}

public enum TaskItemStatus
{
    Todo = 1,
    InProgress = 2,
    InReview = 3,
    Completed = 4
}

public enum TaskPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum TaskCategory
{
    General = 1,
    Engineering = 2,
    Design = 3,
    Operations = 4,
    QA = 5,
    Documentation = 6
}
