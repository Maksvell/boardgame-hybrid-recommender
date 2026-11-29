using BusinessLogicLayer.DTOs.Product;

namespace BusinessLogicLayer.DTOs.ProductView;

public class GetProductViewDto
{
    public DateTime ViewedAt { get; set; }
    public required GetProductDto Product { get; set; }
}
