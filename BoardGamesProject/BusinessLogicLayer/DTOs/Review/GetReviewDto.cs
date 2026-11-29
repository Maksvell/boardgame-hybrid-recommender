using BusinessLogicLayer.DTOs.ReviewPhoto;
using BusinessLogicLayer.DTOs.UserPhoto;

namespace BusinessLogicLayer.DTOs.Review;

public class GetReviewDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public required string Text { get; set; }
    public int Rating { get; set; }
    public int NumOfPositiveReactions { get; set; }
    public int NumOfNegativeReactions { get; set; }
    public bool? CurrentUserReaction { get; set; }
    public DateTime Date { get; set; }
    public List<GetReviewPhotoDto> Photos { get; set; } = [];
    public required string Username { get; set; }
    public required GetUserPhotoDto UserPhoto { get; set; }
}