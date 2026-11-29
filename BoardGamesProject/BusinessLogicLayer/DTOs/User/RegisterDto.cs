namespace BusinessLogicLayer.DTOs.User;

public class RegisterDto
{
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public required string Fullname { get; set; }
    public required string Email { get; set; }
}