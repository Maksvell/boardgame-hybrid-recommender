using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IReviewServices;
using DataAccessLayer.Storage;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Services.ReviewServices;

public class ReviewPhotoService(IUnitOfWork<DataContext> unitOfWork,
    IFileStorage storage) : IReviewPhotoService
{
    private readonly IReviewRepository reviewRepo = (IReviewRepository)unitOfWork.GetRepository<Review>();
    private readonly IRepository<ReviewPhoto> photoRepo = unitOfWork.GetRepository<ReviewPhoto>(false);

    public async Task AddReviewPhotoAsync(int reviewId, IFormFile file)
    {
        if (!(await IsReviewExists(reviewId))) throw new ObjectNotFoundException(typeof(Review));

        var photo = new ReviewPhoto
        {
            ReviewId = reviewId,
        };

        var result = await photoRepo.AddAsync(photo);

        photo.Url = $"{Helpers.Constants.REVIEW_PHOTO_FOLDER}/{reviewId}-{result.Id}";

        await photoRepo.UpdateAsync(photo);

        await storage.SaveAsync(photo.Url, file);
    }

    public async Task DeleteReviewPhotoByIdAsync(int reviewId, int photoId)
    {
        if (!(await IsReviewExists(reviewId))) throw new ObjectNotFoundException(typeof(Review));

        var photo = await reviewRepo.GetPhotoForEntityByIdAsync(reviewId, photoId) ??
            throw new ObjectNotFoundException(typeof(ReviewPhoto));

        if (!string.IsNullOrEmpty(photo.Url)) await storage.DeleteAsync(photo.Url);

        await photoRepo.DeleteAsync(photo);
    }

    private async Task<bool> IsReviewExists(int reviewId)
    {
        return await reviewRepo.AnyAsync(x => x.Id == reviewId);
    }
}