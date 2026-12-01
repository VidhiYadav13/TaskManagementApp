using System.Security.Claims;
using TaskManagementApp.Domain.Enums;

namespace TaskManagementApp.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : 0;
    }

    public static UserRole GetUserRole(this ClaimsPrincipal user)
    {
        var roleClaim = user.FindFirstValue(ClaimTypes.Role);
        return Enum.TryParse<UserRole>(roleClaim, out var role) ? role : UserRole.Member;
    }

    public static string GetFullName(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Name) ?? "User";

    public static string GetAvatarColor(this ClaimsPrincipal user) =>
        user.FindFirstValue("AvatarColor") ?? "#6366f1";

    public static string GetInitials(this ClaimsPrincipal user) =>
        user.FindFirstValue("Initials") ?? "U";

    public static string GetJobTitle(this ClaimsPrincipal user) =>
        user.FindFirstValue("JobTitle") ?? "Team Member";
}
