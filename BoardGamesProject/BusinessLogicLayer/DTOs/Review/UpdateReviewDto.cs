using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.DTOs.Review;

public class UpdateReviewDto
{
    public required int ProductId { get; set; }
    public string? Text { get; set; }
    public int? Rating { get; set; }
    public DateTime? Date { get; set; }
}