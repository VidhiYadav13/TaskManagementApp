using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Services;
using TaskManagementApp.Domain.Entities;
using TaskManagementApp.Domain.Enums;
using TaskManagementApp.Domain.Interfaces;
using TaskManagementApp.Infrastructure.Security;

namespace TaskManagementApp.Tests;

public class TaskServiceTests
{
    private sealed class InMemoryTaskRepo : ITaskRepository
    {
        public readonly List<TaskItem> Items = new();
        private int _nextId = 1;

        public Task<IReadOnlyList<TaskItem>> GetFilteredAsync(TaskQueryFilter filter, CancellationToken ct = default)
        {
            IEnumerable<TaskItem> query = Items;
            if (filter.ScopeUserId.HasValue)
                query = query.Where(t => t.AssignedToUserId == filter.ScopeUserId || t.CreatedByUserId == filter.ScopeUserId);
            return Task.FromResult<IReadOnlyList<TaskItem>>(query.ToList());
        }

        public Task<TaskItem?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(Items.FirstOrDefault(t => t.Id == id));

        public Task<bool> ExistsDuplicateTitleAsync(string title, int? excludeTaskId = null, CancellationToken ct = default)
        {
            var norm = title.Trim().ToLowerInvariant();
            return Task.FromResult(Items.Any(t => t.Title.ToLowerInvariant() == norm && (!excludeTaskId.HasValue || t.Id != excludeTaskId.Value)));
        }

        public Task<TaskItem> AddAsync(TaskItem task, CancellationToken ct = default)
        {
            task.Id = _nextId++;
            Items.Add(task);
            return Task.FromResult(task);
        }

        public Task UpdateAsync(TaskItem task, CancellationToken ct = default) => Task.CompletedTask;

        public Task<bool> UpdateStatusViaStoredProcAsync(int taskId, TaskItemStatus status, CancellationToken ct = default)
        {
            var t = Items.FirstOrDefault(x => x.Id == taskId);
            if (t is null) return Task.FromResult(false);
            t.Status = status;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteViaStoredProcAsync(int taskId, CancellationToken ct = default)
        {
            var t = Items.FirstOrDefault(x => x.Id == taskId);
            if (t is null) return Task.FromResult(false);
            Items.Remove(t);
            return Task.FromResult(true);
        }

        public Task<DashboardStatsSummary> GetDashboardStatsViaStoredProcAsync(int? scopeUserId = null, CancellationToken ct = default) =>
            Task.FromResult(new DashboardStatsSummary(Items.Count, 0, 0, 0, 0, 0, 0, 0));
    }

    private sealed class InMemoryUserRepo : IUserRepository
    {
        public readonly List<AppUser> Users = new()
        {
            new AppUser { Id = 1, FullName = "Admin User", Email = "admin@test.io", Role = UserRole.Admin, IsActive = true },
            new AppUser { Id = 2, FullName = "Member User", Email = "member@test.io", Role = UserRole.Member, IsActive = true }
        };

        public Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

        public Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct = default) =>
            Task.FromResult(Users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));

        public Task<IReadOnlyList<AppUser>> GetAllAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<AppUser>>(Users);

        public Task<AppUser> AddAsync(AppUser user, CancellationToken ct = default)
        {
            user.Id = Users.Count + 1;
            Users.Add(user);
            return Task.FromResult(user);
        }

        public Task UpdateAsync(AppUser user, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class InMemoryActivityRepo : ITaskActivityRepository
    {
        public readonly List<TaskActivity> Activities = new();
        public Task AddAsync(TaskActivity activity, CancellationToken ct = default)
        {
            Activities.Add(activity);
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<TaskActivity>> GetRecentForUserAsync(int? scopeUserId, int take = 8, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<TaskActivity>>(Activities.Take(take).ToList());
    }

    [Fact]
    public async Task CreateTask_RejectsDuplicateTitle_CaseInsensitive()
    {
        var taskRepo = new InMemoryTaskRepo();
        var userRepo = new InMemoryUserRepo();
        var actRepo = new InMemoryActivityRepo();
        var service = new TaskService(taskRepo, userRepo, actRepo);

        var first = await service.CreateTaskAsync(new CreateTaskDto
        {
            Title = "Build API Endpoints",
            DueDate = DateTime.Today.AddDays(2)
        }, 1, UserRole.Admin);

        Assert.True(first.Succeeded);

        var duplicate = await service.CreateTaskAsync(new CreateTaskDto
        {
            Title = "  build api endpoints ",
            DueDate = DateTime.Today.AddDays(3)
        }, 1, UserRole.Admin);

        Assert.False(duplicate.Succeeded);
        Assert.Equal(409, duplicate.StatusCode);
    }

    [Fact]
    public async Task DeleteTask_DeniesMemberRole_AllowsAdmin()
    {
        var taskRepo = new InMemoryTaskRepo();
        var userRepo = new InMemoryUserRepo();
        var actRepo = new InMemoryActivityRepo();
        var service = new TaskService(taskRepo, userRepo, actRepo);

        var created = await service.CreateTaskAsync(new CreateTaskDto
        {
            Title = "RBAC Deletion Test",
            DueDate = DateTime.Today.AddDays(2)
        }, 2, UserRole.Member);

        var memberDelete = await service.DeleteTaskAsync(created.Data!.Id, 2, UserRole.Member);
        Assert.False(memberDelete.Succeeded);
        Assert.Equal(403, memberDelete.StatusCode);

        var adminDelete = await service.DeleteTaskAsync(created.Data!.Id, 1, UserRole.Admin);
        Assert.True(adminDelete.Succeeded);
    }

    [Fact]
    public void PasswordHasher_VerifiesCorrectAndRejectsWrongPassword()
    {
        var hasher = new Pbkdf2PasswordHasherService();
        var hash = hasher.HashPassword("StrongPass@123");

        Assert.True(hasher.VerifyPassword(hash, "StrongPass@123"));
        Assert.False(hasher.VerifyPassword(hash, "WrongPass@123"));
    }
}
