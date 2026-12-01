namespace TaskManagementApp.Infrastructure.Data.StoredProcedures;

public static class StoredProcedureScripts
{
    public static IReadOnlyList<string> All =>
    [
        GetTasksFiltered,
        GetDashboardStats,
        UpdateTaskStatus,
        DeleteTask
    ];

    public const string GetTasksFiltered = """
        CREATE OR ALTER PROCEDURE dbo.sp_GetTasksFiltered
            @SearchTerm NVARCHAR(120) = NULL,
            @Status INT = NULL,
            @Priority INT = NULL,
            @Category INT = NULL,
            @AssignedToUserId INT = NULL,
            @ScopeUserId INT = NULL
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT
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
                au.FullName AS AssignedToName,
                au.AvatarColor AS AssignedToAvatarColor,
                t.CreatedByUserId,
                cu.FullName AS CreatedByName
            FROM dbo.Tasks t
            LEFT JOIN dbo.Users au ON t.AssignedToUserId = au.Id
            INNER JOIN dbo.Users cu ON t.CreatedByUserId = cu.Id
            WHERE (@SearchTerm IS NULL OR t.Title LIKE '%' + @SearchTerm + '%' OR ISNULL(t.Description, '') LIKE '%' + @SearchTerm + '%')
              AND (@Status IS NULL OR t.Status = @Status)
              AND (@Priority IS NULL OR t.Priority = @Priority)
              AND (@Category IS NULL OR t.Category = @Category)
              AND (@AssignedToUserId IS NULL OR t.AssignedToUserId = @AssignedToUserId)
              AND (@ScopeUserId IS NULL OR t.AssignedToUserId = @ScopeUserId OR t.CreatedByUserId = @ScopeUserId)
            ORDER BY
                CASE WHEN t.Status = 4 THEN 1 ELSE 0 END ASC,
                t.Priority DESC,
                t.DueDate ASC,
                t.CreatedAt DESC;
        END
        """;

    public const string GetDashboardStats = """
        CREATE OR ALTER PROCEDURE dbo.sp_GetDashboardStats
            @ScopeUserId INT = NULL
        AS
        BEGIN
            SET NOCOUNT ON;

            DECLARE @Today DATE = CAST(GETDATE() AS DATE);

            SELECT
                COUNT(*) AS TotalTasks,
                ISNULL(SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END), 0) AS TodoCount,
                ISNULL(SUM(CASE WHEN Status = 2 THEN 1 ELSE 0 END), 0) AS InProgressCount,
                ISNULL(SUM(CASE WHEN Status = 3 THEN 1 ELSE 0 END), 0) AS InReviewCount,
                ISNULL(SUM(CASE WHEN Status = 4 THEN 1 ELSE 0 END), 0) AS CompletedCount,
                ISNULL(SUM(CASE WHEN Status <> 4 AND CAST(DueDate AS DATE) < @Today THEN 1 ELSE 0 END), 0) AS OverdueCount,
                ISNULL(SUM(CASE WHEN Priority IN (3, 4) AND Status <> 4 THEN 1 ELSE 0 END), 0) AS HighOrCriticalCount,
                ISNULL(SUM(EstimatedHours), 0) AS TotalEstimatedHours
            FROM dbo.Tasks
            WHERE (@ScopeUserId IS NULL OR AssignedToUserId = @ScopeUserId OR CreatedByUserId = @ScopeUserId);
        END
        """;

    public const string UpdateTaskStatus = """
        CREATE OR ALTER PROCEDURE dbo.sp_UpdateTaskStatus
            @TaskId INT,
            @Status INT
        AS
        BEGIN
            SET NOCOUNT ON;

            UPDATE dbo.Tasks
            SET
                Status = @Status,
                UpdatedAt = SYSUTCDATETIME(),
                CompletedAt = CASE WHEN @Status = 4 THEN SYSUTCDATETIME() ELSE NULL END
            WHERE Id = @TaskId;

            SELECT @@ROWCOUNT AS AffectedRows;
        END
        """;

    public const string DeleteTask = """
        CREATE OR ALTER PROCEDURE dbo.sp_DeleteTask
            @TaskId INT
        AS
        BEGIN
            SET NOCOUNT ON;
            BEGIN TRANSACTION;

            DELETE FROM dbo.TaskActivities WHERE TaskItemId = @TaskId;
            DELETE FROM dbo.Tasks WHERE Id = @TaskId;

            DECLARE @Deleted INT = @@ROWCOUNT;
            COMMIT TRANSACTION;

            SELECT @Deleted AS AffectedRows;
        END
        """;
}
