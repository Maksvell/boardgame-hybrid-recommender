namespace BusinessLogicLayer.DTOs.Order;

public class CheckoutItemDto
{
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public required int Quantity { get; set; }
}