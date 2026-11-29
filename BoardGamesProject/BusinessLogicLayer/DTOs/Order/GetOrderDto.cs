namespace BusinessLogicLayer.DTOs.Order;

public class GetOrderDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string Status { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime EstimatedDeliveryDate { get; set; }
    public required string PaymentType { get; set; }
    public required string DeliveryType { get; set; }
    public decimal Price { get; set; }

    public required List<GetProductOrderDto> ElementsOfOrder { get; set; }
}