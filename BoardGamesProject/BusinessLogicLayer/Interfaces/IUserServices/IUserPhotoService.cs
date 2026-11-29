using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Interfaces.IUserServices;

public interface IUserPhotoService
{
    Task AddPhotoAsync(int id, IFormFile file);
    Task SetMainPhotoByIdAsync(int userId, int photoId);
    Task DeletePhotoByIdAsync(int userId, int photoId);
}