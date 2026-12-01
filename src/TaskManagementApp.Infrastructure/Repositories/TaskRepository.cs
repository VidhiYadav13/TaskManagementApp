using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaskManagementApp.Domain.Entities;
using TaskManagementApp.Domain.Enums;
using TaskManagementApp.Domain.Interfaces;
using TaskManagementApp.Infrastructure.Data;

namespace TaskManagementApp.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TaskItem>> GetFilteredAsync(TaskQueryFilter filter, CancellationToken ct = default)
    {
        var results = new List<TaskItem>();
        var connection = (SqlConnection)_context.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;

        if (shouldClose)
            await connection.OpenAsync(ct);

        try
        {
            await using var cmd = new SqlCommand("dbo.sp_GetTasksFiltered", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@SearchTerm", (object?)filter.SearchTerm ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", filter.Status.HasValue ? (int)filter.Status.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Priority", filter.Priority.HasValue ? (int)filter.Priority.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Category", filter.Category.HasValue ? (int)filter.Category.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedToUserId", (object?)filter.AssignedToUserId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ScopeUserId", (object?)filter.ScopeUserId ?? DBNull.Value);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var assignedId = reader.IsDBNull("AssignedToUserId") ? (int?)null : reader.GetInt32("AssignedToUserId");
                var assignedName = reader.IsDBNull("AssignedToName") ? null : reader.GetString("AssignedToName");
                var assignedColor = reader.IsDBNull("AssignedToAvatarColor") ? null : reader.GetString("AssignedToAvatarColor");
                var createdById = reader.GetInt32("CreatedByUserId");
                var createdByName = reader.GetString("CreatedByName");

                results.Add(new TaskItem
                {
                    Id = reader.GetInt32("Id"),
                    Title = reader.GetString("Title"),
                    Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                    Status = (TaskItemStatus)reader.GetInt32("Status"),
                    Priority = (TaskPriority)reader.GetInt32("Priority"),
                    Category = (TaskCategory)reader.GetInt32("Category"),
                    DueDate = reader.GetDateTime("DueDate"),
                    EstimatedHours = reader.GetDecimal("EstimatedHours"),
                    CreatedAt = reader.GetDateTime("CreatedAt"),
                    UpdatedAt = reader.IsDBNull("UpdatedAt") ? null : reader.GetDateTime("UpdatedAt"),
                    CompletedAt = reader.IsDBNull("CompletedAt") ? null : reader.GetDateTime("CompletedAt"),
                    AssignedToUserId = assignedId,
                    AssignedToUser = assignedId.HasValue && assignedName is not null
                        ? new AppUser
                        {
                            Id = assignedId.Value,
                            FullName = assignedName,
                            AvatarColor = assignedColor ?? "#6366f1"
                        }
                        : null,
                    CreatedByUserId = createdById,
                    CreatedByUser = new AppUser
                    {
                        Id = createdById,
                        FullName = createdByName
                    }
                });
            }
        }
        finally
        {
            if (shouldClose)
                await connection.CloseAsync();
        }

        return results;
    }

    public async Task<TaskItem?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
    {
        return await _context.Tasks
            .Include(t => t.AssignedToUser)
            .Include(t => t.CreatedByUser)
            .Include(t => t.Activities)
                .ThenInclude(a => a.User)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<bool> ExistsDuplicateTitleAsync(string title, int? excludeTaskId = null, CancellationToken ct = default)
    {
        var normalized = title.Trim().ToLower();
        return await _context.Tasks.AnyAsync(
            t => t.Title.ToLower() == normalized && (!excludeTaskId.HasValue || t.Id != excludeTaskId.Value),
            ct);
    }

    public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken ct = default)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(ct);
        return task;
    }

    public async Task UpdateAsync(TaskItem task, CancellationToken ct = default)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> UpdateStatusViaStoredProcAsync(int taskId, TaskItemStatus status, CancellationToken ct = default)
    {
        var connection = (SqlConnection)_context.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;

        if (shouldClose)
            await connection.OpenAsync(ct);

        try
        {
            await using var cmd = new SqlCommand("dbo.sp_UpdateTaskStatus", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            cmd.Parameters.AddWithValue("@Status", (int)status);

            var result = await cmd.ExecuteScalarAsync(ct);
            return result is int rows && rows > 0;
        }
        finally
        {
            if (shouldClose)
                await connection.CloseAsync();
        }
    }

    public async Task<bool> DeleteViaStoredProcAsync(int taskId, CancellationToken ct = default)
    {
        var connection = (SqlConnection)_context.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;

        if (shouldClose)
            await connection.OpenAsync(ct);

        try
        {
            await using var cmd = new SqlCommand("dbo.sp_DeleteTask", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            var result = await cmd.ExecuteScalarAsync(ct);
            return result is int rows && rows > 0;
        }
        finally
        {
            if (shouldClose)
                await connection.CloseAsync();
        }
    }

    public async Task<DashboardStatsSummary> GetDashboardStatsViaStoredProcAsync(int? scopeUserId = null, CancellationToken ct = default)
    {
        var connection = (SqlConnection)_context.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;

        if (shouldClose)
            await connection.OpenAsync(ct);

        try
        {
            await using var cmd = new SqlCommand("dbo.sp_GetDashboardStats", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@ScopeUserId", (object?)scopeUserId ?? DBNull.Value);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
            {
                return new DashboardStatsSummary(
                    TotalTasks: reader.GetInt32("TotalTasks"),
                    TodoCount: reader.GetInt32("TodoCount"),
                    InProgressCount: reader.GetInt32("InProgressCount"),
                    InReviewCount: reader.GetInt32("InReviewCount"),
                    CompletedCount: reader.GetInt32("CompletedCount"),
                    OverdueCount: reader.GetInt32("OverdueCount"),
                    HighOrCriticalCount: reader.GetInt32("HighOrCriticalCount"),
                    TotalEstimatedHours: reader.GetDecimal("TotalEstimatedHours"));
            }
        }
        finally
        {
            if (shouldClose)
                await connection.CloseAsync();
        }

        return new DashboardStatsSummary(0, 0, 0, 0, 0, 0, 0, 0m);
    }
}
