using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.DTOs.Review;

public class SetReviewDto
{
    public int? UserId { get; set; }
    public required int ProductId { get; set; }
    public string? Text { get; set; }
    public required int Rating { get; set; }
    public DateTime? Date { get; set; }
}