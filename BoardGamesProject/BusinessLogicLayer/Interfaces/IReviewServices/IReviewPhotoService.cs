using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Interfaces.IReviewServices;

public interface IReviewPhotoService
{
    Task AddReviewPhotoAsync(int reviewId, IFormFile file);
    Task DeleteReviewPhotoByIdAsync(int reviewId, int photoId);
}
