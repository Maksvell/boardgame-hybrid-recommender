namespace BusinessLogicLayer.DTOs.Order;

public class CheckoutSessionDto
{
    public required string Currency { get; set; }
    public required List<CheckoutItemDto> Items { get; set; }
}