using BusinessLogicLayer.DTOs.UserPhoto;

namespace BusinessLogicLayer.DTOs.User;

public class GetUserDto
{
    public int Id { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public GetUserPhotoDto? MainPhoto { get; set; }
}