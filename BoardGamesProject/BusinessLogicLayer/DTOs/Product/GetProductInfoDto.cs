using BusinessLogicLayer.DTOs.GameInfo;
using BusinessLogicLayer.DTOs.ProductPhoto;

namespace BusinessLogicLayer.DTOs.Product;

public class GetProductInfoDto
{
    public int Id { get; set; }
    public required string ProductType { get; set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public required int Amount { get; set; }
    public string? Description { get; set; }
    public string? Publisher { get; set; }
    public float Rating { get; set; }
    public int AmountOfReviews { get; set; }
    public bool IsActive { get; set; }
    public List<string>? Themes { get; set; }
    public List<GetProductPhotoDto>? Photos { get; set; }
    public GetGameInfoDto? GameInfo { get; set; }
}