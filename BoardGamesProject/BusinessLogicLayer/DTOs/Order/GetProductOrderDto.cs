namespace BusinessLogicLayer.DTOs.Order;

public class GetProductOrderDto
{
    public required int Count { get; set; }
    public required string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
}