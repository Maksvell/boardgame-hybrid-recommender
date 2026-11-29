using AutoMapper;
using BusinessLogicLayer.DTOs.Review;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices;
using BusinessLogicLayer.Interfaces.IReviewServices;
using DataAccessLayer.Storage;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ReviewServices;

public class ReviewService(IUnitOfWork<DataContext> unitOfWork,
    IMapper mapper, IProductService productService, IFileStorage storage) : IReviewService
{
    private readonly IReviewRepository reviewRepo = (IReviewRepository)unitOfWork.GetRepository<Review>();
    private readonly IRepository<Reaction> reactionRepo = unitOfWork.GetRepository<Reaction>(false);

    #region *** Main methods ***

    public async Task<PagedList<GetReviewDto>> GetPaginatedAndSortedReviewsForProductAsync(int productId, ReviewParams reviewParams, int? userId = null)
    {
        var reviews = await reviewRepo.GetPaginatedAndSortedReviewsForProductAsync(productId, reviewParams);

        var reviewDtos = mapper.Map<PagedList<GetReviewDto>>(reviews, opt => opt.Items["UserId"] = userId);

        foreach (var photo in reviewDtos
            .Where(x => x.Photos != null && x.Photos.Count != 0)
            .SelectMany(x => x.Photos)
            .Where(p => !string.IsNullOrEmpty(p.Url)))
        {
            photo.Url = storage.GetUrl(photo.Url);
        }

        foreach (var photo in reviewDtos
            .Where(x => x.UserPhoto != null)
            .Select(x => x.UserPhoto)
            .Where(p => !string.IsNullOrEmpty(p.Url)))
        {
            photo.Url = storage.GetUrl(photo.Url);
        }

        return reviewDtos;
    }

    public async Task<GetReviewDto?> GetProductReviewByUserAsync(int productId, int userId)
    {
        var review = await reviewRepo.GetProductReviewByUserAsync(productId, userId);

        if (review == null) return null;

        var reviewDto = mapper.Map<GetReviewDto>(review, opt => opt.Items["UserId"] = userId);

        foreach (var photo in reviewDto.Photos!.Where(p => !string.IsNullOrEmpty(p.Url)))
        {
            photo.Url = storage.GetUrl(photo.Url);
        }

        if (reviewDto.UserPhoto != null && !string.IsNullOrEmpty(reviewDto.UserPhoto.Url))
        {
            reviewDto.UserPhoto.Url = storage.GetUrl(reviewDto.UserPhoto.Url);
        }

        return reviewDto;
    }

    public async Task AddReviewByUserAsync(SetReviewDto dto, int userId)
    {
        if (!await productService.IsProductExistsAsync(dto.ProductId)) throw new ObjectNotFoundException(typeof(Product));

        if (await ReviewExistsAsync(dto.ProductId, userId)) throw new OnlyOneReviewException(userId, dto.ProductId);

        var review = mapper.Map<Review>(dto);

        review.Date = DateTime.UtcNow;
        review.UserId = userId;

        var result = await reviewRepo.AddAsync(review);

        await productService.UpdateProductRatingByIdAsync(review.ProductId);
    }

    public async Task UpdateReviewByUserAsync(UpdateReviewDto dto, int userId)
    {
        if (!await productService.IsProductExistsAsync(dto.ProductId)) throw new ObjectNotFoundException(typeof(Product));

        var review = await reviewRepo.GetProductReviewByUserAsync(dto.ProductId, userId) ?? throw new ObjectNotFoundException(typeof(Review));

        mapper.Map(dto, review);

        review.Date = DateTime.UtcNow;

        await reviewRepo.UpdateAsync(review);

        await productService.UpdateProductRatingByIdAsync(review.ProductId);
    }

    public async Task DeleteItemByIdAsync(int id) //for mods usage
    {
        var review = await reviewRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Review));

        await reviewRepo.DeleteAsync(review);

        await productService.UpdateProductRatingByIdAsync(review.ProductId);
    }

    public async Task DeleteReviewByUserAsync(int id, int userId) //for user usage
    {
        var review = await reviewRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Review));

        if (review.UserId != userId) throw new UserHaveNoAccessException(userId, "delete others review");

        var photos = await reviewRepo.GetAllPhotosForEntityAsync(id);

        if (photos != null)
        {
            foreach (var photo in photos.Where(p => !string.IsNullOrEmpty(p.Url)))
            {
                await storage.DeleteAsync(photo.Url!);
            }

            await reviewRepo.DeleteRangePhotosAsync(photos);
        }

        await reviewRepo.DeleteAsync(review);

        await productService.UpdateProductRatingByIdAsync(review.ProductId);
    }

    private async Task<bool> ReviewExistsAsync(int productId, int userId)
    {
        return await reviewRepo.AnyAsync(x =>
            x.ProductId == productId && x.UserId == userId);
    }

    #endregion

    #region *** Reaction methods ***

    private async Task<Reaction?> GetReactionIfExistsAsync(int reviewId, int userId)
    {
        return await reactionRepo.FirstOrDefaultAsync(x =>
            x.ReviewId == reviewId && x.UserId == userId);
    }

    public async Task UpdateReactionToReviewAsync(int reviewId, bool isPositive, int userId)
    {
        var review = await reviewRepo.GetByIdAsync(reviewId) ?? throw new ObjectNotFoundException(typeof(Review));

        var reaction = await GetReactionIfExistsAsync(reviewId, userId);

        if (reaction == null)
        {
            var dto = new ReactionDto()
            {
                ReviewId = reviewId,
                UserId = userId,
                IsPositive = isPositive
            };

            reaction = mapper.Map<Reaction>(dto);

            await reactionRepo.AddAsync(reaction);

            if (isPositive) review.NumOfPositiveReactions++;
            else review.NumOfNegativeReactions++;
        }
        else
        {
            if (reaction.IsPositive) review.NumOfPositiveReactions--;
            else review.NumOfNegativeReactions--;

            await reactionRepo.DeleteAsync(reaction);
        }

        await reviewRepo.UpdateAsync(review);
    }

    #endregion
}