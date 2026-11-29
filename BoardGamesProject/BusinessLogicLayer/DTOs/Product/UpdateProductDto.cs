using BusinessLogicLayer.DTOs.GameInfo;
using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.DTOs.Product;

public class UpdateProductDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? Amount { get; set; }
    public string? Description { get; set; }
    public string? Publisher { get; set; }
    public int? ProductTypeId { get; set; }
    public UpdateGameInfoDto? GameInfo { get; set; }

    public override string ToString()
    {
        var gameInfo = GameInfo != null ? GameInfo.ToString() : Constants.NA_STRING;

        return $"Name: {Name ?? Constants.NA_STRING}, Price: {Price?.ToString("C") ?? Constants.NA_STRING}, Amount: {Amount ?? 0}, " +
               $"Description: {Description ?? Constants.NA_STRING}, Publisher: {Publisher ?? Constants.NA_STRING}, " +
               $"ProductTypeId: {ProductTypeId?.ToString() ?? Constants.NA_STRING}, GameInfo: {gameInfo}";
    }
}