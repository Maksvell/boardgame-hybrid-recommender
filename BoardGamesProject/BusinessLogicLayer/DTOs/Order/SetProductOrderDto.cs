namespace BusinessLogicLayer.DTOs.Order;

public class SetProductOrderDto
{
    public required int ProductId { get; set; }
    public int? OrderId { get; set; }
    public required int Count { get; set; }
    public decimal? Price { get; set; }
}