using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Web.Extensions;

namespace TaskManagementApp.Web.Controllers.Api;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class UsersApiController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersApiController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Lists all workspace users and their RBAC roles (Admin only).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await _userService.GetAllUsersAsync(ct));

    /// <summary>
    /// Creates a new user with a specified role (Admin only).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto, CancellationToken ct)
    {
        var result = await _userService.CreateUserAsync(dto, ct);
        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage, field = result.ErrorField });

        return CreatedAtAction(nameof(GetAll), new { id = result.Data!.Id }, result.Data);
    }

    /// <summary>
    /// Updates a user's RBAC role or active status (Admin only).
    /// </summary>
    [HttpPatch("{id:int}/role")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateUserRoleDto dto, CancellationToken ct)
    {
        var result = await _userService.UpdateUserRoleAsync(id, dto, User.GetUserId(), ct);
        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });

        return Ok(result.Data);
    }
}
