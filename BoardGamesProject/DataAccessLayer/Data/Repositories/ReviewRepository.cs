using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data.Repositories;

public class ReviewRepository(DataContext context) 
    : Repository<Review>(context), IReviewRepository
{
    public async Task<PagedList<Review>> GetPaginatedAndSortedReviewsForProductAsync(int productId, ReviewParams reviewParams)
    {
        var query = context.Reviews
            .Where(x => x.ProductId == productId)
            .Include(x => x.ReviewPhotos)
            .Include(x => x.User)
            .ThenInclude(x => x.Photos)
            .Include(x => x.Reactions)
            .AsQueryable();

        if (reviewParams.WithText)
        {
            query = query.Where(x => !string.IsNullOrEmpty(x.Text));
        }

        query = reviewParams.OrderBy switch
        {
            "popular" => query.OrderByDescending(x => (x.NumOfPositiveReactions - x.NumOfNegativeReactions)),
            "positive" => query.OrderByDescending(x => x.Rating),
            "negative" => query.OrderBy(x => x.Rating),
            "oldest" => query.OrderBy(x => x.Date),
            _ => query.OrderByDescending(x => x.Date)
        };

        return await PagedList<Review>.CreateAsync(query, reviewParams.PageNumber, reviewParams.PageSize);
    }

    public Task<Review?> GetProductReviewByUserAsync(int productId, int userId)
    {
        return context.Reviews
            .Include(x => x.ReviewPhotos)
            .Include(x => x.User)
            .ThenInclude(x => x.Photos)
            .Include(x => x.Reactions)
            .SingleOrDefaultAsync(x => x.ProductId == productId && x.UserId == userId);
    }

    public Task<bool> IsReviewExistAsync(int id)
    {
        return context.Reviews.AnyAsync(x => x.Id == id);
    }

    public Task<bool> IsReviewForUserAsync(int reviewId, int userId)
    {
        return context.Reviews
            .AnyAsync(x => x.Id == reviewId && x.UserId == userId);
    }

    public async Task<IEnumerable<ReviewPhoto>?> GetAllPhotosForEntityAsync(int entityId)
    {
        return await context.ReviewPhotos
            .Where(x => x.ReviewId == entityId)
            .ToListAsync();
    }

    public Task<ReviewPhoto?> GetPhotoForEntityByIdAsync(int reviewId, int photoId)
    {
        return context.ReviewPhotos
            .FirstOrDefaultAsync(p => p.ReviewId == reviewId && p.Id == photoId);
    }

    public async Task AddRangePhotosAsync(IEnumerable<ReviewPhoto> photos)
    {
        await context.ReviewPhotos.AddRangeAsync(photos);
        await context.SaveChangesAsync();
    }

    public async Task DeleteRangePhotosAsync(IEnumerable<ReviewPhoto> photos)
    {
        context.ReviewPhotos.RemoveRange(photos);
        await context.SaveChangesAsync();
    }

    public Task<bool> EntityHasPhotosAsync(int id)
    {
        return context.Reviews
            .AnyAsync(x => x.Id == id && x.ReviewPhotos.Count != 0);
    }
}
