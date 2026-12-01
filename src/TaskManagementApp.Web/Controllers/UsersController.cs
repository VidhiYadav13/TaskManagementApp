using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Interfaces;
using TaskManagementApp.Domain.Enums;
using TaskManagementApp.Web.Extensions;
using TaskManagementApp.Web.Models;

namespace TaskManagementApp.Web.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var users = await _userService.GetAllUsersAsync(ct);
        return View(new UsersIndexViewModel { Users = users });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "NewUser")] CreateUserDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            TempData["ToastError"] = string.Join(" ", errors);
            return RedirectToAction(nameof(Index));
        }

        var result = await _userService.CreateUserAsync(dto, ct);
        if (!result.Succeeded)
            TempData["ToastError"] = result.ErrorMessage;
        else
            TempData["ToastSuccess"] = $"User '{result.Data!.FullName}' created with role {result.Data.Role}.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRole(int id, UserRole role, bool isActive, CancellationToken ct)
    {
        var result = await _userService.UpdateUserRoleAsync(
            id,
            new UpdateUserRoleDto { Role = role, IsActive = isActive },
            User.GetUserId(),
            ct);

        if (!result.Succeeded)
            TempData["ToastError"] = result.ErrorMessage;
        else
            TempData["ToastSuccess"] = $"Updated {result.Data!.FullName} to {result.Data.Role}.";

        return RedirectToAction(nameof(Index));
    }
}
