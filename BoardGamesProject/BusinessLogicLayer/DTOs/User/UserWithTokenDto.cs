namespace BusinessLogicLayer.DTOs.User;

public class UserWithTokenDto
{
    public required string Username { get; set; }
    public required int Id { get; set; }
    public required string Token { get; set; }
    public required string RefreshToken { get; set; }
}