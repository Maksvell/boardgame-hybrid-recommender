using BusinessLogicLayer.DTOs.ProductPhoto;

namespace BusinessLogicLayer.DTOs.Product;

public class GetProductDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public float Rating { get; set; }
    public int AmountOfReviews { get; set; }
    public string? AmountOfPlayers { get; set; }
    public string? AgeLimit { get; set; }
    public GetProductPhotoDto? MainPhoto { get; set; }
}