using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;

namespace DataAccessLayer.Interfaces;

public interface IReviewRepository : IRepository<Review>, IWithPhotoRepository<ReviewPhoto>
{
    Task<PagedList<Review>> GetPaginatedAndSortedReviewsForProductAsync(int productId, ReviewParams reviewParams);
    Task<bool> IsReviewExistAsync(int id);
    Task<bool> IsReviewForUserAsync(int reviewId, int userId);
    Task<Review?> GetProductReviewByUserAsync(int productId, int userId);
}