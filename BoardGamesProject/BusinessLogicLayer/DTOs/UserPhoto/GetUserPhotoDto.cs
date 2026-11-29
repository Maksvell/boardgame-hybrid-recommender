namespace BusinessLogicLayer.DTOs.UserPhoto;

public class GetUserPhotoDto
{
    public int Id { get; set; }
    public required string Url { get; set; }
    public bool IsMain { get; set; }
}