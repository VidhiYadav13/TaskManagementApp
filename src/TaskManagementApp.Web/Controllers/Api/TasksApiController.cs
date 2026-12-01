using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Web.Extensions;

namespace TaskManagementApp.Web.Controllers.Api;

[ApiController]
[Route("api/tasks")]
[Authorize]
[Produces("application/json")]
public class TasksApiController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksApiController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Retrieves tasks using MS SQL Server Stored Procedure (dbo.sp_GetTasksFiltered), scoped by RBAC role.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] TaskFilterDto filter, CancellationToken ct)
    {
        var tasks = await _taskService.GetTasksAsync(filter, User.GetUserId(), User.GetUserRole(), ct);
        return Ok(tasks);
    }

    /// <summary>
    /// Retrieves a single task by ID including its activity timeline.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await _taskService.GetTaskByIdAsync(id, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>
    /// Creates a new task with server-side validation (required fields, lengths, non-past due date, duplicate title check).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto, CancellationToken ct)
    {
        var result = await _taskService.CreateTaskAsync(dto, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage, field = result.ErrorField });

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    /// <summary>
    /// Updates an existing task with full validation and RBAC authorization.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto, CancellationToken ct)
    {
        var result = await _taskService.UpdateTaskAsync(id, dto, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage, field = result.ErrorField });

        return Ok(result.Data);
    }

    /// <summary>
    /// Atomically updates task status via MS SQL Stored Procedure (dbo.sp_UpdateTaskStatus).
    /// </summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto dto, CancellationToken ct)
    {
        var result = await _taskService.UpdateTaskStatusAsync(id, dto.Status, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>
    /// Adds a comment to a task's activity timeline.
    /// </summary>
    [HttpPost("{id:int}/comments")]
    [ProducesResponseType(typeof(TaskActivityDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AddComment(int id, [FromBody] AddTaskCommentDto dto, CancellationToken ct)
    {
        var result = await _taskService.AddCommentAsync(id, dto.Comment, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });

        return StatusCode(StatusCodes.Status201Created, result.Data);
    }

    /// <summary>
    /// Permanently deletes a task via MS SQL Stored Procedure (dbo.sp_DeleteTask). Restricted to Admin and Manager roles.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _taskService.DeleteTaskAsync(id, User.GetUserId(), User.GetUserRole(), ct);
        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });

        return NoContent();
    }
}
