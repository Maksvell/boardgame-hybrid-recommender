using BusinessLogicLayer.Enums;

namespace BusinessLogicLayer.DTOs.User;

public class UpdateUserRoleDto
{
    public required RolesEnum Role { get; set; }
}