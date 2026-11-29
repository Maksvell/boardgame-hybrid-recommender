using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Interfaces.IUserServices;
using DataAccessLayer.Storage;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Services.UserServices;

public class UserPhotoService(IUnitOfWork<DataContext> unitOfWork, IFileStorage storage) : IUserPhotoService
{
    private readonly IUserRepository usersRepo = (IUserRepository)unitOfWork.GetRepository<User>();
    private readonly IRepository<UserPhoto> photoRepo = unitOfWork.GetRepository<UserPhoto>(false);

    public async Task AddPhotoAsync(int id, IFormFile file)
    {
        if (!await usersRepo.IsUserExistAsync(id)) throw new ObjectNotFoundException(typeof(User));

        var isMain = !await usersRepo.EntityHasPhotosAsync(id);

        var photo = new UserPhoto
        {
            UserId = id,
            IsMain = isMain
        };

        var result = await photoRepo.AddAsync(photo);

        photo.Url = $"{Constants.USER_PHOTO_FOLDER}/{id}-{result.Id}";

        await photoRepo.UpdateAsync(photo);

        await storage.SaveAsync(photo.Url, file);
    }

    public async Task SetMainPhotoByIdAsync(int userId, int photoId)
    {
        var photo = await usersRepo.GetPhotoForEntityByIdAsync(userId, photoId) ??
            throw new ObjectNotFoundException(typeof(UserPhoto));

        var mainPhoto = await photoRepo.FirstOrDefaultAsync(x => x.UserId == userId && x.IsMain);

        if (mainPhoto is not null)
        {
            mainPhoto.IsMain = false;
            await photoRepo.UpdateAsync(mainPhoto);
        }

        photo.IsMain = true;

        await photoRepo.UpdateAsync(photo);
    }

    public async Task DeletePhotoByIdAsync(int userId, int photoId)
    {
        var photo = await usersRepo.GetPhotoForEntityByIdAsync(userId, photoId) ??
            throw new ObjectNotFoundException(typeof(UserPhoto));

        if (photo.IsMain) throw new MainPhotoException(photoId, typeof(UserPhoto));

        await storage.DeleteAsync($"{Constants.USER_PHOTO_FOLDER}/{userId}-{photoId}");

        await photoRepo.DeleteAsync(photo);
    }
}