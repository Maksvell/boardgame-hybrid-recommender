namespace BusinessLogicLayer.DTOs.Review;

public class ReactionDto
{
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public bool IsPositive { get; set; }
}
