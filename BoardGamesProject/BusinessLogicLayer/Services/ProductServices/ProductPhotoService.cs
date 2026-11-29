using BusinessLogicLayer.DTOs.History;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IHistoryServices;
using BusinessLogicLayer.Interfaces.IProductServices;
using DataAccessLayer.Storage;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Services.ProductServices;

public class ProductPhotoService(IUnitOfWork<DataContext> unitOfWork,
    IHistoryService historyService, IFileStorage storage) : IProductPhotoService
{
    private readonly IProductRepository productsRepo = (IProductRepository)unitOfWork.GetRepository<Product>();
    private readonly IRepository<ProductPhoto> photoRepo = unitOfWork.GetRepository<ProductPhoto>(false);

    public async Task AddPhotoWithHistoryAsync(int productId, int userId, IFormFile file)
    {
        if (!await productsRepo.IsProductExistAsync(productId)) throw new ObjectNotFoundException(typeof(Product));

        var isMain = !await productsRepo.EntityHasPhotosAsync(productId);

        var photo = new ProductPhoto
        {
            ProductId = productId,
            IsMain = isMain
        };
        var result = await photoRepo.AddAsync(photo);

        photo.Url = $"{Helpers.Constants.PRODUCT_PHOTO_FOLDER}/{productId}-{result.Id}";

        await photoRepo.UpdateAsync(photo);

        await storage.SaveAsync(photo.Url, file);

        var history = new SetHistoryDto
        {
            UserId = userId,
            ProductId = productId,
            Title = $"Adding photo to product #{productId}",
            Description = $"New photo #{result.Id}, url = {photo.Url}"
        };

        await historyService.AddItemAsync(history);
    }

    public async Task SetMainPhotoByIdWithHistoryAsync(int productId, int userId, int photoId)
    {
        var photo = await productsRepo.GetPhotoForEntityByIdAsync(productId, photoId) ??
            throw new ObjectNotFoundException(typeof(ProductPhoto));

        var mainPhoto = await photoRepo.FirstOrDefaultAsync(x => x.ProductId == productId && x.IsMain);

        if (mainPhoto is not null)
        {
            mainPhoto.IsMain = false;
            await photoRepo.UpdateAsync(mainPhoto);
        }

        photo.IsMain = true;

        await photoRepo.UpdateAsync(photo);

        var history = new SetHistoryDto
        {
            UserId = userId,
            ProductId = productId,
            Title = $"Changing main photo to product #{productId}",
            Description = $"Old main photo #{mainPhoto?.Id.ToString() ?? "null"}, new main photo = {photo.Id}"
        };

        await historyService.AddItemAsync(history);
    }

    public async Task DeletePhotoByIdWithHistoryAsync(int productId, int userId, int photoId)
    {
        var photo = await productsRepo.GetPhotoForEntityByIdAsync(productId, photoId) ??
            throw new ObjectNotFoundException(typeof(ProductPhoto));

        if (photo.IsMain) throw new MainPhotoException(photoId, typeof(ProductPhoto));

        await storage.DeleteAsync($"{Helpers.Constants.PRODUCT_PHOTO_FOLDER}/{productId}-{photoId}");

        var history = new SetHistoryDto
        {
            UserId = userId,
            ProductId = productId,
            Title = $"Deleting photo to product #{productId}",
            Description = $"Deleted photo id #{photo.Id}, url = {photo.Url}"
        };

        await historyService.AddItemAsync(history);

        await photoRepo.DeleteAsync(photo);
    }
}