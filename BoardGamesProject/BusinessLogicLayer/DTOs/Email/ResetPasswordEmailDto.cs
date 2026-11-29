namespace BusinessLogicLayer.DTOs.Email;

public class ResetPasswordEmailDto
{
    public ResetPasswordEmailDto(string userName, string token, string resetPageUrl)
    {
        UserName = userName;
        Token = token;
        ResetPageUrl = resetPageUrl;
    }

    public string UserName { get; set; }
    public string Token { get; set; }
    public string ResetPageUrl { get; set; }
}