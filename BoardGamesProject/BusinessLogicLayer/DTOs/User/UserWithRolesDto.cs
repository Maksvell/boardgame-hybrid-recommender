using BusinessLogicLayer.DTOs.UserPhoto;

namespace BusinessLogicLayer.DTOs.User;

public class UserWithRolesDto
{
    public required int Id { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public List<int> Roles { get; set; } = [];
    public GetUserPhotoDto? MainPhoto { get; set; }
}