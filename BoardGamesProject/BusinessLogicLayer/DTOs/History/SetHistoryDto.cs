namespace BusinessLogicLayer.DTOs.History;

public class SetHistoryDto
{
    public required int UserId { get; set; }
    public required int ProductId { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
}