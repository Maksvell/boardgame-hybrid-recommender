using BusinessLogicLayer.Enums;

namespace BusinessLogicLayer.Helpers;

public static class RolesEnumHelper
{
    public static string GetRoleString(int role)
    {
        return role switch
        {
            (int)RolesEnum.User => "User",
            (int)RolesEnum.Worker => "Worker",
            (int)RolesEnum.Moderator => "Moderator",
            (int)RolesEnum.Admin => "Admin",
            _ => "Unknown"
        };
    }

    public static int GetRoleFromString(string roleString)
    {
        return roleString.ToLower() switch
        {
            "user" => (int)RolesEnum.User,
            "worker" => (int)RolesEnum.Worker,
            "moderator" => (int)RolesEnum.Moderator,
            "admin" => (int)RolesEnum.Admin,
            _ => throw new ArgumentException("Invalid role type")
        };
    }
}
