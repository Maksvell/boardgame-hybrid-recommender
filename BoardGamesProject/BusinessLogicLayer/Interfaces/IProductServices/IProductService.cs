using BusinessLogicLayer.DTOs.GameFile;
using BusinessLogicLayer.DTOs.Product;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using BusinessLogicLayer.DTOs.Recommendation;

namespace BusinessLogicLayer.Interfaces.IProductServices;

public interface IProductService
{
    Task<PagedList<GetProductDto>> GetPaginatedItemsAsync(ProductParamsDto productParams, bool isActive = true);
    Task<GetProductInfoDto> GetItemByIdAsync(int id, bool isModerator = false);
    Task AddProductWithHistoryAsync(SetProductDto productDto, int userId);
    Task UpdateItemWithHistoryAsync(int id, UpdateProductDto productDto, int userId);
    Task DeleteProductWithHistoryAsync(int id, int userId);
    Task UpdateRangeWithHistoryAsync(List<Product> products, List<UpdateProductAmountDto> changes, int userId);
    Task UpdateProductRatingByIdAsync(int id);
    Task ReturnDeletedProductWithHistoryAsync(int productId, int userId);
    Task DeleteProductCompletlyAsync(int productId);
    Task AddFileAsync(int productId, SetGameFileDto dto);
    Task DeleteFileAsync(int productId, int gameFileId);
    Task<bool> IsProductExistsAsync(int productId);
    Task<List<GetProductDto>> GetRecommendationsAsync(int userId, RecommendationParamsDto parameters);
    Task<List<GetProductDto>> GetSimilarAsync(int productId, int limit = 10);
}