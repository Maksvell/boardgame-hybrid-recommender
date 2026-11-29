using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Interfaces.IProductServices;

public interface IProductPhotoService
{
    Task AddPhotoWithHistoryAsync(int productId, int userId, IFormFile file);
    Task SetMainPhotoByIdWithHistoryAsync(int productId, int userId, int photoId);
    Task DeletePhotoByIdWithHistoryAsync(int productId, int userId, int photoId);
}