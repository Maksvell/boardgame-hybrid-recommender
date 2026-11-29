using BusinessLogicLayer.DTOs.UserPhoto;

namespace BusinessLogicLayer.DTOs.User;

public class GetUserInfoDto
{
    public int Id { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public string? Fullname { get; set; }
    public string? Description { get; set; }
    public string? Interests { get; set; }
    public List<GetUserPhotoDto> Photos { get; set; } = [];
    public List<int> Roles { get; set; } = [];
}