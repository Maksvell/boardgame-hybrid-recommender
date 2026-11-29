using BusinessLogicLayer.Exceptions;
using System.Security.Claims;

namespace BusinessLogicLayer.Extensions;

public static class ClaimsPrincipleExtensions
{
    public static string GetUsername(this ClaimsPrincipal user)
    {
        var username = user.FindFirstValue(ClaimTypes.Name)
            ?? throw new ClaimException(nameof(ClaimTypes.Name));

        return username;
    }

    public static int GetUserId(this ClaimsPrincipal user)
    {
        var userId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new ClaimException(nameof(ClaimTypes.NameIdentifier)));

        return userId;
    }

    public static string GetUserRole(this ClaimsPrincipal user)
    {
        var userRole = user.FindFirstValue(ClaimTypes.Role)
            ?? throw new ClaimException(nameof(ClaimTypes.Role));

        return userRole;
    }
}