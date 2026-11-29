using BusinessLogicLayer.DTOs.Review;
using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.Interfaces.IReviewServices;

public interface IReviewService
{
    Task<PagedList<GetReviewDto>> GetPaginatedAndSortedReviewsForProductAsync(int productId, ReviewParams reviewParams, int? userId = null);
    Task<GetReviewDto?> GetProductReviewByUserAsync(int productId, int userId);
    Task UpdateReactionToReviewAsync(int reviewId, bool isPositive, int userId);
    Task AddReviewByUserAsync(SetReviewDto dto, int userId);
    Task UpdateReviewByUserAsync(UpdateReviewDto dto, int userId);
    Task DeleteReviewByUserAsync(int id, int userId);
    Task DeleteItemByIdAsync(int id);
}