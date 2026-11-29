using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;

namespace DataAccessLayer.Interfaces;

public interface IProductRepository : IRepository<Product>, IWithPhotoRepository<ProductPhoto>
{
    Task<PagedList<Product>> GetPaginatedAndFilteredProductsAsync(ProductParams productParams, bool IsActive = true);
    Task UpdateProductRatingByIdAsync(int id);
    Task<Product?> GetProductByIdAsync(int id);
    Task<bool> IsProductExistAsync(int id);
    Task<List<Product>> GetProductsByIdsAsync(IReadOnlyList<int> ids);
    Task<List<int>> GetPopularProductIdsAsync(int limit, int? excludeUserId = null);
}