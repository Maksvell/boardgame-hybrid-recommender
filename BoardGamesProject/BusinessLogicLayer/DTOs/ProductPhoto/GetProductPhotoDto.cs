namespace BusinessLogicLayer.DTOs.ProductPhoto;

public class GetProductPhotoDto
{
    public int Id { get; set; }
    public required string Url { get; set; }
    public bool IsMain { get; set; }
}