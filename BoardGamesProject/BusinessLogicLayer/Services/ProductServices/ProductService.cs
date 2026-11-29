using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using AutoMapper;
using BusinessLogicLayer.DTOs.Product;
using DataAccessLayer.Storage;
using BusinessLogicLayer.DTOs.History;
using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.DTOs.GameInfo;
using BusinessLogicLayer.Interfaces.IProductServices;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using BusinessLogicLayer.Interfaces.IHistoryServices;
using BusinessLogicLayer.DTOs.GameFile;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.DTOs.Recommendation;
using BusinessLogicLayer.Interfaces.IRecommendationServices;
using Microsoft.Extensions.Logging;

namespace BusinessLogicLayer.Services.ProductServices;

public class ProductService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper,
    IThemeProductService themeProductService, IHistoryService historyService,
    IGameInfoService gameInfoService, IGameFilesService gameFilesService, IFileStorage storage,
    IRecommendationClient recommendationClient, ILogger<ProductService> logger) : IProductService
{
    private readonly IProductRepository productsRepo = (IProductRepository)unitOfWork.GetRepository<Product>();

    #region *** Get methods ***

    public async Task<PagedList<GetProductDto>> GetPaginatedItemsAsync(ProductParamsDto productParamsDto, bool isActive = true)
    {
        var productParams = mapper.Map<ProductParams>(productParamsDto);

        var products = await productsRepo.GetPaginatedAndFilteredProductsAsync(productParams, isActive);

        var productDtos = mapper.Map<PagedList<GetProductDto>>(products);

        foreach (var product in productDtos.Where(x =>
            !string.IsNullOrEmpty(x.MainPhoto?.Url)))
        {
            product.MainPhoto!.Url = storage.GetUrl(product.MainPhoto.Url);
        }

        return productDtos;
    }

    public async Task<List<GetProductDto>> GetRecommendationsAsync(int userId, RecommendationParamsDto parameters)
    {
        // персональні рекомендації формує окремий модуль; якщо він недоступний - популярні ігри
        var ids = await recommendationClient.GetRecommendationsAsync(userId, parameters);

        if (ids is { Count: > 0 })
        {
            var recommended = await MapProductsAsync(ids);
            if (IsCatalogMatch(ids.Count, recommended.Count)) return recommended;
        }

        var popular = await productsRepo.GetPopularProductIdsAsync(parameters.Limit, userId);
        return await MapProductsAsync(popular);
    }

    public async Task<List<GetProductDto>> GetSimilarAsync(int productId, int limit = 10)
    {
        if (!await productsRepo.IsProductExistAsync(productId)) throw new ObjectNotFoundException(typeof(Product));

        var ids = await recommendationClient.GetSimilarAsync(productId, limit);

        if (ids is { Count: > 0 })
        {
            var similar = await MapProductsAsync(ids);
            if (IsCatalogMatch(ids.Count, similar.Count)) return similar;
        }

        var popular = (await productsRepo.GetPopularProductIdsAsync(limit + 1)).Where(id => id != productId).Take(limit).ToList();
        return await MapProductsAsync(popular);
    }

    /// <summary>
    /// Перевіряє, що ігри з відповіді рекомендаційного модуля є в каталозі. Якщо більшості немає,
    /// модуль працює не з базою магазину (наприклад, REC_SOURCE=bgg) і його відповідь відкидається.
    /// </summary>
    private bool IsCatalogMatch(int returned, int found)
    {
        if (found * 2 >= returned) return true;

        logger.LogError("Recommender returned {Returned} products, only {Found} exist in the catalog. " +
                        "Check that the recommender runs with REC_SOURCE=db against this database", returned, found);
        return false;
    }

    private async Task<List<GetProductDto>> MapProductsAsync(IReadOnlyList<int> ids)
    {
        var products = await productsRepo.GetProductsByIdsAsync(ids);

        var productDtos = mapper.Map<List<GetProductDto>>(products);

        foreach (var product in productDtos.Where(x =>
            !string.IsNullOrEmpty(x.MainPhoto?.Url)))
        {
            product.MainPhoto!.Url = storage.GetUrl(product.MainPhoto.Url);
        }

        return productDtos;
    }

    public async Task<GetProductInfoDto> GetItemByIdAsync(int id, bool isModerator = false)
    {
        var product = await productsRepo.GetProductByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Product));

        if (!isModerator && !product.IsActive) throw new ObjectDeletedException(id);

        var productDto = mapper.Map<GetProductInfoDto>(product);

        foreach (var photo in productDto.Photos!.Where(p => !string.IsNullOrEmpty(p.Url)))
        {
            photo.Url = storage.GetUrl(photo.Url);
        }


        if (productDto.GameInfo != null)
        {
            foreach (var file in productDto.GameInfo!.GameFiles!.Where(f => !string.IsNullOrEmpty(f.Url)))
            {
                file.Url = storage.GetUrl(file.Url);
            }
        }

        return productDto;
    }

    #endregion

    #region *** Main methods ***

    public async Task AddProductWithHistoryAsync(SetProductDto productDto, int userId)
    {
        var product = mapper.Map<Product>(productDto);

        var result = await productsRepo.AddAsync(product);

        if (productDto.ThemeIds != null)
        {
            List<ThemeProductDto> themeProducts = [];
            foreach (int id in productDto.ThemeIds)
            {
                var themeProductDto = new ThemeProductDto
                {
                    ProductId = result.Id,
                    ThemeId = id
                };
                themeProducts.Add(themeProductDto);
            }
            await themeProductService.AddRangeAsync(themeProducts);
        }

        if (productDto.GameInfo != null)
        {
            await gameInfoService.AddItemAsync(productDto.GameInfo, result.Id);
        }

        var history = new SetHistoryDto
        {
            UserId = userId,
            ProductId = result.Id,
            Title = $"Adding product #{result.Id}",
            Description = result.ToString()!
        };

        await historyService.AddItemAsync(history);
    }

    public async Task UpdateItemWithHistoryAsync(int id, UpdateProductDto productDto, int userId)
    {
        var product = await productsRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Product));
        var oldProductString = product.ToString();
        var gameInfoId = await gameInfoService.GetIdByProductIdAsync(id);

        mapper.Map(productDto, product);

        await productsRepo.UpdateAsync(product);

        if (productDto.GameInfo != null)
        {
            if (gameInfoId == null)
            {
                var gameInfoDto = mapper.Map<SetGameInfoDto>(productDto.GameInfo);
                await gameInfoService.AddItemAsync(gameInfoDto, id);
            }
            else
            {
                await gameInfoService.UpdateItemByIdAsync(gameInfoId.Value, productDto.GameInfo);
            }
        }

        var history = new SetHistoryDto
        {
            UserId = userId,
            ProductId = id,
            Title = $"Updating product #{id}",
            Description = oldProductString + " -> " + productDto.ToString()
        };

        await historyService.AddItemAsync(history);
    }

    public async Task DeleteProductWithHistoryAsync(int id, int userId)
    {
        var product = await productsRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Product));
        var oldProductString = product.ToString();

        product.IsActive = false;

        await productsRepo.UpdateAsync(product);

        var history = new SetHistoryDto
        {
            UserId = userId,
            ProductId = id,
            Title = $"Deleting product #{id}",
            Description = oldProductString
        };

        await historyService.AddItemAsync(history);
    }

    #endregion

    #region *** Deleted product methods ***

    public async Task ReturnDeletedProductWithHistoryAsync(int productId, int userId)
    {
        var product = await productsRepo.GetProductByIdAsync(productId) ?? throw new ObjectNotFoundException(typeof(Product));

        if (product.IsActive) throw new ObjectStillActiveException(productId);

        product.IsActive = true;

        await productsRepo.UpdateAsync(product);

        var history = new SetHistoryDto
        {
            UserId = userId,
            ProductId = productId,
            Title = $"Returning deleted product #{productId}",
            Description = $"{product}"
        };

        await historyService.AddItemAsync(history);
    }

    public async Task DeleteProductCompletlyAsync(int productId)
    {
        var product = await productsRepo.GetProductByIdAsync(productId) ?? throw new ObjectNotFoundException(typeof(Product));

        if (product.IsActive) throw new ObjectStillActiveException(productId);

        var photos = await productsRepo.GetAllPhotosForEntityAsync(productId);

        if (photos != null)
        {
            foreach (var photo in photos.Where(p => !string.IsNullOrEmpty(p.Url)))
            {
                await storage.DeleteAsync(photo.Url!);
            }

            await productsRepo.DeleteRangePhotosAsync(photos);
        }

        if (product.GameInfo != null)
        {
            // файли й ідентифікатор беремо до видалення характеристик: після нього EF обнуляє навігацію product.GameInfo
            var gameInfoId = product.GameInfo.Id;
            var files = product.GameInfo.GameFiles?.ToList() ?? new List<GameFiles>();

            if (files.Count > 0) await gameFilesService.DeleteRangeFilesAsync(files);

            await gameInfoService.DeleteItemByIdAsync(gameInfoId);
        }

        await historyService.DeleteRangeForProductAsync(productId);

        await productsRepo.DeleteAsync(product);
    }

    #endregion

    #region *** Other methods ***

    public async Task UpdateRangeWithHistoryAsync(List<Product> products, List<UpdateProductAmountDto> changes, int userId)
    {
        var histories = new List<SetHistoryDto>();

        foreach (var product in products)
        {
            var change = changes.FirstOrDefault(x => x.ProductId == product.Id);

            histories.Add(new SetHistoryDto
            {
                UserId = userId,
                ProductId = product.Id,
                Title = $"User made/canceled order with some of product #{product.Id}",
                Description = $"Amount: {change!.AmountBefore} -> Amount: {change.AmountAfter}"
            });
        }

        await historyService.AddRangeAsync(histories);

        await productsRepo.SaveChangesAsync();
    }

    public async Task UpdateProductRatingByIdAsync(int id)
    {
        await productsRepo.UpdateProductRatingByIdAsync(id);
    }

    public async Task<bool> IsProductExistsAsync(int productId)
    {
        return await productsRepo.IsProductExistAsync(productId);
    }

    #endregion

    #region *** GameRules service ***

    public async Task AddFileAsync(int productId, SetGameFileDto gameFileDto)
    {
        if (!await productsRepo.IsProductExistAsync(productId)) throw new ObjectNotFoundException(typeof(Product));

        if ((await productsRepo.GetByIdAsync(productId))!.ProductTypeId != Helpers.Constants.GAME_TYPE_ID) 
            throw new ProductIsNotGameException(productId);

        var gameInfoId = await gameInfoService.GetIdByProductIdAsync(productId) ?? throw new ObjectNotFoundException(typeof(GameInfo));

        await gameFilesService.AddFileAsync(gameInfoId, gameFileDto);
    }

    public async Task DeleteFileAsync(int productId, int gameFileId)
    {
        if (!await productsRepo.IsProductExistAsync(productId)) throw new ObjectNotFoundException(typeof(Product));

        await gameFilesService.DeleteFileAsync(gameFileId);
    }

    #endregion
}