namespace BusinessLogicLayer.DTOs.Email;

public class ConfirmEmailViewDto
{
    public ConfirmEmailViewDto(string userName, string resetPageUrl)
    {
        UserName = userName;
        Url = resetPageUrl;
    }

    public string UserName { get; set; }
    public string Url { get; set; }
}