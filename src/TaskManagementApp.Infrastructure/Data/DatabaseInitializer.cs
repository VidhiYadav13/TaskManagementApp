using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Domain.Entities;
using TaskManagementApp.Domain.Enums;
using TaskManagementApp.Infrastructure.Data.StoredProcedures;

namespace TaskManagementApp.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");

        await context.Database.EnsureCreatedAsync();

        foreach (var procSql in StoredProcedureScripts.All)
        {
            await context.Database.ExecuteSqlRawAsync(procSql);
        }

        logger.LogInformation("MS SQL Server database and stored procedures verified.");

        if (await context.Users.AnyAsync())
            return;

        var admin = new AppUser
        {
            FullName = "Aarav Mehta",
            Email = "admin@taskflow.io",
            PasswordHash = passwordHasher.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            JobTitle = "Engineering Director",
            AvatarColor = "#6366f1",
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-20)
        };

        var manager = new AppUser
        {
            FullName = "Elena Rostova",
            Email = "manager@taskflow.io",
            PasswordHash = passwordHasher.HashPassword("Manager@123"),
            Role = UserRole.Manager,
            JobTitle = "Product Lead",
            AvatarColor = "#0ea5e9",
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-18)
        };

        var member = new AppUser
        {
            FullName = "Marcus Chen",
            Email = "member@taskflow.io",
            PasswordHash = passwordHasher.HashPassword("Member@123"),
            Role = UserRole.Member,
            JobTitle = "Full-Stack Developer",
            AvatarColor = "#10b981",
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-15)
        };

        var designer = new AppUser
        {
            FullName = "Sofia Alvarez",
            Email = "sofia@taskflow.io",
            PasswordHash = passwordHasher.HashPassword("Member@123"),
            Role = UserRole.Member,
            JobTitle = "UI/UX Designer",
            AvatarColor = "#ec4899",
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-12)
        };

        context.Users.AddRange(admin, manager, member, designer);
        await context.SaveChangesAsync();

        var today = DateTime.Today;
        var tasks = new List<TaskItem>
        {
            new()
            {
                Title = "Implement MS SQL Stored Procedures for Task Queries",
                Description = "Create parameterized T-SQL stored procedures for filtered task search, dashboard aggregations, and atomic status updates.",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.High,
                Category = TaskCategory.Engineering,
                DueDate = today.AddDays(-2),
                EstimatedHours = 6m,
                AssignedToUserId = member.Id,
                CreatedByUserId = admin.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-8),
                CompletedAt = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                Title = "Design Kanban Drag-and-Drop Micro-Interactions",
                Description = "Refine smooth elevation transitions, drop-zone glow states, and completion feedback animations across desktop and tablet viewports.",
                Status = TaskItemStatus.InProgress,
                Priority = TaskPriority.Critical,
                Category = TaskCategory.Design,
                DueDate = today.AddDays(1),
                EstimatedHours = 8m,
                AssignedToUserId = designer.Id,
                CreatedByUserId = manager.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new()
            {
                Title = "Configure Role-Based Access Control Policies",
                Description = "Enforce Admin, Manager, and Member permissions across MVC controllers and Web API endpoints with clean 403 handling.",
                Status = TaskItemStatus.InReview,
                Priority = TaskPriority.Critical,
                Category = TaskCategory.Engineering,
                DueDate = today.AddDays(2),
                EstimatedHours = 5m,
                AssignedToUserId = member.Id,
                CreatedByUserId = admin.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            },
            new()
            {
                Title = "Write Swagger OpenAPI Examples & Postman Collection",
                Description = "Document all GET, POST, PUT, PATCH, and DELETE endpoints with request schemas, status codes, and validation samples.",
                Status = TaskItemStatus.InProgress,
                Priority = TaskPriority.Medium,
                Category = TaskCategory.Documentation,
                DueDate = today.AddDays(4),
                EstimatedHours = 3.5m,
                AssignedToUserId = manager.Id,
                CreatedByUserId = admin.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new()
            {
                Title = "Audit Client & Server Validation Edge Cases",
                Description = "Verify past-date rejection, duplicate task title detection, email regex checks, and friendly inline validation messages.",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.High,
                Category = TaskCategory.QA,
                DueDate = today.AddDays(3),
                EstimatedHours = 4m,
                AssignedToUserId = member.Id,
                CreatedByUserId = manager.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                Title = "Prepare Production Azure SQL Migration Script",
                Description = "Bundle EF Core schema and idempotent stored procedures into an automated release pipeline step.",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.Medium,
                Category = TaskCategory.Operations,
                DueDate = today.AddDays(7),
                EstimatedHours = 5m,
                AssignedToUserId = admin.Id,
                CreatedByUserId = admin.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new()
            {
                Title = "Optimize Dashboard KPI Aggregation Performance",
                Description = "Benchmark sp_GetDashboardStats execution plan and ensure index coverage on Status and DueDate.",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.Low,
                Category = TaskCategory.Engineering,
                DueDate = today.AddDays(10),
                EstimatedHours = 3m,
                AssignedToUserId = member.Id,
                CreatedByUserId = manager.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new()
            {
                Title = "Finalize Dark Mode Contrast & Accessibility Audit",
                Description = "Ensure WCAG AA contrast compliance across status badges, priority pills, and validation alerts.",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.Medium,
                Category = TaskCategory.Design,
                DueDate = today.AddDays(-1),
                EstimatedHours = 2.5m,
                AssignedToUserId = designer.Id,
                CreatedByUserId = manager.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-6),
                CompletedAt = DateTime.UtcNow.AddDays(-1)
            }
        };

        context.Tasks.AddRange(tasks);
        await context.SaveChangesAsync();

        var activities = new List<TaskActivity>
        {
            new()
            {
                TaskItemId = tasks[0].Id,
                UserId = member.Id,
                Action = "Status Changed",
                Details = "Moved task from In Review to Completed after Stored Procedure benchmarks passed.",
                CreatedAt = DateTime.UtcNow.AddHours(-18)
            },
            new()
            {
                TaskItemId = tasks[1].Id,
                UserId = designer.Id,
                Action = "Comment",
                Details = "Added spring physics timing curves for Kanban card lift and drop states.",
                CreatedAt = DateTime.UtcNow.AddHours(-9)
            },
            new()
            {
                TaskItemId = tasks[2].Id,
                UserId = admin.Id,
                Action = "Status Changed",
                Details = "Moved task from In Progress to In Review for security sign-off.",
                CreatedAt = DateTime.UtcNow.AddHours(-4)
            },
            new()
            {
                TaskItemId = tasks[4].Id,
                UserId = manager.Id,
                Action = "Task Created",
                Details = "Assigned QA validation audit to Marcus Chen.",
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            }
        };

        context.TaskActivities.AddRange(activities);
        await context.SaveChangesAsync();
    }
}
