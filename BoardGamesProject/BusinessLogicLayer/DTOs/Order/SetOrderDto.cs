namespace BusinessLogicLayer.DTOs.Order;

public class SetOrderDto
{
    public int? UserId { get; set; }
    public int? Status { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? EstimatedDeliveryDate { get; set; }
    public required int PaymentType { get; set; }
    public required int DeliveryType { get; set; }
    public decimal? Price { get; set; }

    public required List<SetProductOrderDto> ElementsOfOrder { get; set; }
}