using Microsoft.EntityFrameworkCore;
using TaskManagementApp.Domain.Entities;
using TaskManagementApp.Domain.Interfaces;
using TaskManagementApp.Infrastructure.Data;

namespace TaskManagementApp.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLower();
        return await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalized, ct);
    }

    public async Task<IReadOnlyList<AppUser>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Users.OrderBy(u => u.Role).ThenBy(u => u.FullName).ToListAsync(ct);

    public async Task<AppUser> AddAsync(AppUser user, CancellationToken ct = default)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);
        return user;
    }

    public async Task UpdateAsync(AppUser user, CancellationToken ct = default)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(ct);
    }
}

public class TaskActivityRepository : ITaskActivityRepository
{
    private readonly AppDbContext _context;

    public TaskActivityRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(TaskActivity activity, CancellationToken ct = default)
    {
        _context.TaskActivities.Add(activity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<TaskActivity>> GetRecentForUserAsync(int? scopeUserId, int take = 8, CancellationToken ct = default)
    {
        var query = _context.TaskActivities
            .Include(a => a.User)
            .Include(a => a.TaskItem)
            .AsQueryable();

        if (scopeUserId.HasValue)
        {
            query = query.Where(a =>
                a.TaskItem != null &&
                (a.TaskItem.AssignedToUserId == scopeUserId || a.TaskItem.CreatedByUserId == scopeUserId));
        }

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .ToListAsync(ct);
    }
}
