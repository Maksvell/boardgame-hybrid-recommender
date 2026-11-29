namespace BusinessLogicLayer.DTOs.History;

public class GetHistoryDto
{
    public int Id { get; set; }
    public required int UserId { get; set; }
    public required int ProductId { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public DateTime Date { get; set; }
}