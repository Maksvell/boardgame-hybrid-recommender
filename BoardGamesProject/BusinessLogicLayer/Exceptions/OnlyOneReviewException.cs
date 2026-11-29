namespace BusinessLogicLayer.Exceptions;

public class OnlyOneReviewException(int userId, int productId) : Exception($"User #{userId} already has product #{productId}")
{
    public int UserId { get; } = userId;
    public int ProductId { get; } = productId;
}