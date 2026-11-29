namespace BusinessLogicLayer.DTOs.Product;

public class UpdateProductAmountDto
{
    public int ProductId { get; set; }
    public int? AmountBefore { get; set; }
    public int? AmountAfter { get; set; }
}