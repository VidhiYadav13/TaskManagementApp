using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Domain.Enums;
using TaskManagementApp.Web.Extensions;
using TaskManagementApp.Web.Models;

namespace TaskManagementApp.Web.Controllers;

[Authorize]
public class TasksController : Controller
{
    private readonly ITaskService _taskService;
    private readonly IUserService _userService;

    public TasksController(ITaskService taskService, IUserService userService)
    {
        _taskService = taskService;
        _userService = userService;
    }

    public async Task<IActionResult> Index(
        [FromQuery] TaskFilterDto filter,
        [FromQuery] string viewMode = "board",
        CancellationToken ct = default)
    {
        var userId = User.GetUserId();
        var role = User.GetUserRole();

        var tasks = await _taskService.GetTasksAsync(filter, userId, role, ct);
        var users = await _userService.GetAssignableUsersAsync(ct);

        var vm = new TaskIndexViewModel
        {
            Tasks = tasks,
            AssignableUsers = users,
            Filter = filter,
            ViewMode = viewMode == "list" ? "list" : "board",
            CurrentUserRole = role,
            CurrentUserId = userId
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var role = User.GetUserRole();
        var result = await _taskService.GetTaskByIdAsync(id, userId, role, ct);

        if (!result.Succeeded)
        {
            if (result.StatusCode == 403)
                return RedirectToAction("AccessDenied", "Account");
            TempData["ToastError"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        return View(new TaskDetailsViewModel
        {
            Task = result.Data!,
            CurrentUserRole = role,
            CurrentUserId = userId
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var role = User.GetUserRole();
        var users = await _userService.GetAssignableUsersAsync(ct);

        return View(new TaskFormViewModel
        {
            CreateModel = new CreateTaskDto
            {
                DueDate = DateTime.Today.AddDays(3),
                AssignedToUserId = User.GetUserId()
            },
            AssignableUsers = users,
            CanAssignToOthers = role is UserRole.Admin or UserRole.Manager
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "CreateModel")] CreateTaskDto createModel, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var role = User.GetUserRole();

        if (!ModelState.IsValid)
        {
            return View(await BuildCreateFormAsync(createModel, role, ct));
        }

        var result = await _taskService.CreateTaskAsync(createModel, userId, role, ct);
        if (!result.Succeeded)
        {
            var key = string.IsNullOrEmpty(result.ErrorField)
                ? string.Empty
                : $"CreateModel.{result.ErrorField}";
            ModelState.AddModelError(key, result.ErrorMessage ?? "Could not create task.");
            return View(await BuildCreateFormAsync(createModel, role, ct));
        }

        TempData["ToastSuccess"] = $"Task '{result.Data!.Title}' created successfully.";
        return RedirectToAction(nameof(Details), new { id = result.Data.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var role = User.GetUserRole();
        var result = await _taskService.GetTaskByIdAsync(id, userId, role, ct);

        if (!result.Succeeded)
        {
            if (result.StatusCode == 403)
                return RedirectToAction("AccessDenied", "Account");
            TempData["ToastError"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var task = result.Data!;
        var users = await _userService.GetAssignableUsersAsync(ct);

        return View(new TaskFormViewModel
        {
            UpdateModel = new UpdateTaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Category = task.Category,
                Status = task.Status,
                DueDate = task.DueDate.Date,
                EstimatedHours = task.EstimatedHours,
                AssignedToUserId = task.AssignedToUserId
            },
            AssignableUsers = users,
            CanAssignToOthers = role is UserRole.Admin or UserRole.Manager
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "UpdateModel")] UpdateTaskDto updateModel, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var role = User.GetUserRole();

        if (!ModelState.IsValid)
        {
            return View(await BuildEditFormAsync(updateModel, role, ct));
        }

        var result = await _taskService.UpdateTaskAsync(id, updateModel, userId, role, ct);
        if (!result.Succeeded)
        {
            if (result.StatusCode == 403)
                return RedirectToAction("AccessDenied", "Account");

            var key = string.IsNullOrEmpty(result.ErrorField)
                ? string.Empty
                : $"UpdateModel.{result.ErrorField}";
            ModelState.AddModelError(key, result.ErrorMessage ?? "Could not update task.");
            return View(await BuildEditFormAsync(updateModel, role, ct));
        }

        TempData["ToastSuccess"] = $"Task '{result.Data!.Title}' updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, TaskItemStatus status, CancellationToken ct)
    {
        var result = await _taskService.UpdateTaskStatusAsync(id, status, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
        {
            TempData["ToastError"] = result.ErrorMessage;
        }
        else
        {
            TempData["ToastSuccess"] = $"Status updated to {status}.";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int id, [Bind(Prefix = "NewComment")] AddTaskCommentDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["ToastError"] = "Comment must be between 2 and 500 characters.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await _taskService.AddCommentAsync(id, dto.Comment, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
            TempData["ToastError"] = result.ErrorMessage;
        else
            TempData["ToastSuccess"] = "Comment posted.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _taskService.DeleteTaskAsync(id, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
            TempData["ToastError"] = result.ErrorMessage;
        else
            TempData["ToastSuccess"] = "Task permanently deleted.";

        return RedirectToAction(nameof(Index));
    }

    private async Task<TaskFormViewModel> BuildCreateFormAsync(CreateTaskDto dto, UserRole role, CancellationToken ct) =>
        new()
        {
            CreateModel = dto,
            AssignableUsers = await _userService.GetAssignableUsersAsync(ct),
            CanAssignToOthers = role is UserRole.Admin or UserRole.Manager
        };

    private async Task<TaskFormViewModel> BuildEditFormAsync(UpdateTaskDto dto, UserRole role, CancellationToken ct) =>
        new()
        {
            UpdateModel = dto,
            AssignableUsers = await _userService.GetAssignableUsersAsync(ct),
            CanAssignToOthers = role is UserRole.Admin or UserRole.Manager
        };
}
