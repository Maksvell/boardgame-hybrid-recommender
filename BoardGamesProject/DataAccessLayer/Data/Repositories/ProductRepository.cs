using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data.Repositories;

public class ProductRepository(DataContext context) : Repository<Product>(context), IProductRepository
{
    public async Task<PagedList<Product>> GetPaginatedAndFilteredProductsAsync(ProductParams productParams, bool IsActive = true)
    {
        var query = context.Products
            .Include(x => x.ProductType)
            .Include(x => x.ProductPhotos.Where(ph => ph.IsMain))
            .Include(p => p.ThemeProducts)
                .ThenInclude(p => p.Theme)
            .Include(p => p.GameInfo)
                .ThenInclude(gi => gi!.GenreGames)
                    .ThenInclude(gg => gg.Genre)
            .Include(p => p.GameInfo)
                .ThenInclude(gi => gi!.CategoryGames)
                    .ThenInclude(cg => cg.Category)
            .Include(p => p.GameInfo)
                .ThenInclude(gi => gi!.MechanicGames)
                    .ThenInclude(mg => mg.Mechanic)
            .Include(p => p.GameInfo)
                .ThenInclude(gi => gi!.GameFiles)
            .Include(p => p.Reviews)
            .AsQueryable();

        query = query.Where(x => x.IsActive == IsActive);

        if (!string.IsNullOrEmpty(productParams.Search))
        {
            query = query.Where(p => EF.Functions.Like(p.Name!.ToLower(), $"%{productParams.Search.ToLower()}%"));
        }

        query = query.Where(x => x.Price >= productParams.MinPrice && x.Price <= productParams.MaxPrice);

        query = query.Where(x => !x.ProductType.Name.Equals(Constants.PRODUCT_TYPE_GAME) ||
            (x.GameInfo!.AgeLimit >= productParams.MinAge &&
            x.GameInfo!.AgeLimit <= productParams.MaxAge) ||
            !x.GameInfo!.AgeLimit.HasValue);

        query = query.Where(x => !x.ProductType.Name.Equals(Constants.PRODUCT_TYPE_GAME) ||
            (x.GameInfo!.MinAmountOfPlayers >= productParams.MinAmountOfPlayers &&
            x.GameInfo!.MaxAmountOfPlayers <= productParams.MaxAmountOfPlayers) ||
            (!x.GameInfo!.MinAmountOfPlayers.HasValue &&
            !x.GameInfo!.MaxAmountOfPlayers.HasValue));

        if (productParams.InStock)
        {
            query = query.Where(x => x.Amount > 0);
        }

        if (productParams.TypeNames is not null && productParams.TypeNames.Count != 0)
        {
            var typeNamesLower = productParams.TypeNames.Select(t => t.ToLower()).ToList();
            query = query.Where(x => typeNamesLower.Contains(x.ProductType.Name.ToLower()));
        }

        if (productParams.ThemeNames is not null && productParams.ThemeNames.Count != 0)
        {
            var themeNamesLower = productParams.ThemeNames.Select(t => t.ToLower()).ToList();
            query = query.Where(x => x.ThemeProducts.Any(tp =>
                themeNamesLower.Contains(tp.Theme.Name.ToLower())));
        }

        if (productParams.GenreNames is not null && productParams.GenreNames.Count != 0)
        {
            var genreNamesLower = productParams.GenreNames.Select(g => g.ToLower()).ToList();
            query = query.Where(x => x.GameInfo!.GenreGames.Any(gg =>
                genreNamesLower.Contains(gg.Genre.Name.ToLower())));
        } 

        if (productParams.CategoryNames is not null && productParams.CategoryNames.Count != 0)
        {
            var categoryNamesLower = productParams.CategoryNames.Select(g => g.ToLower()).ToList();
            query = query.Where(x => x.GameInfo!.CategoryGames.Any(cg =>
                categoryNamesLower.Contains(cg.Category.Name.ToLower())));
        }

        if (productParams.MechanicNames is not null && productParams.MechanicNames.Count != 0)
        {
            var mechanicNamesLower = productParams.MechanicNames.Select(m => m.ToLower()).ToList();
            query = query.Where(x => x.GameInfo!.MechanicGames.Any(mg =>
                mechanicNamesLower.Contains(mg.Mechanic.Name.ToLower())));
        }

        query = productParams.OrderBy switch
        {
            "name" => query.OrderBy(x => x.Name),
            "higher-price" => query.OrderByDescending(x => x.Price),
            "lower-price" => query.OrderBy(x => x.Price),
            "rating" => query.OrderByDescending(x => x.Rating),
            _ => query.OrderByDescending(x => x.Rating),
        };

        return await PagedList<Product>.CreateAsync(query.AsSplitQuery(), productParams.PageNumber, productParams.PageSize);
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        return context.Products
            .Where(x => x.Id == id)
            .Include(x => x.ProductType)
            .Include(x => x.ProductPhotos)
            .Include(p => p.ThemeProducts)
                .ThenInclude(p => p.Theme)
            .Include(p => p.GameInfo)
                .ThenInclude(gi => gi!.GenreGames)
                    .ThenInclude(gg => gg.Genre)
            .Include(p => p.GameInfo)
                .ThenInclude(gi => gi!.CategoryGames)
                    .ThenInclude(cg => cg.Category)
            .Include(p => p.GameInfo)
                .ThenInclude(gi => gi!.MechanicGames)
                    .ThenInclude(mg => mg.Mechanic)
            .Include(p => p.GameInfo)
                .ThenInclude(gi => gi!.GameFiles)
            .Include(p => p.Reviews)
            .AsSplitQuery()
            .FirstOrDefaultAsync();
    }

    public Task<bool> IsProductExistAsync(int id)
    {
        return context.Products.AnyAsync(x => x.Id == id);
    }

    public async Task UpdateProductRatingByIdAsync(int id)
    {
        var product = await context.Products
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return;

        if (product.Reviews.Count > 0)
        {
            product.Rating = (float)product.Reviews.Average(r => r.Rating);
        }
        else
        {
            product.Rating = 0;
        }

        context.Products.Update(product);
        await context.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProductPhoto>?> GetAllPhotosForEntityAsync(int entityId)
    {
        return await context.ProductPhotos
            .Where(x => x.ProductId == entityId)
            .ToListAsync();
    }

    public Task<ProductPhoto?> GetPhotoForEntityByIdAsync(int productId, int photoId)
    {
        return context.ProductPhotos
            .FirstOrDefaultAsync(p => p.Id == photoId && p.ProductId == productId);
    }

    public async Task AddRangePhotosAsync(IEnumerable<ProductPhoto> photos)
    {
        await context.ProductPhotos.AddRangeAsync(photos);
        await context.SaveChangesAsync();
    }

    public async Task DeleteRangePhotosAsync(IEnumerable<ProductPhoto> photos)
    {
        context.ProductPhotos.RemoveRange(photos);
        await context.SaveChangesAsync();
    }

    public Task<bool> EntityHasPhotosAsync(int id)
    {
        return context.Products
            .AnyAsync(x => x.Id == id && x.ProductPhotos.Count != 0);
    }

    public async Task<List<Product>> GetProductsByIdsAsync(IReadOnlyList<int> ids)
    {
        var products = await WithDetails(context.Products.Where(p => ids.Contains(p.Id) && p.IsActive))
            .AsSplitQuery()
            .ToListAsync();

        // зберігаємо порядок, у якому ідентифікатори повернув рекомендаційний модуль
        var order = ids.Select((id, index) => (id, index)).ToDictionary(x => x.id, x => x.index);
        return products.OrderBy(p => order[p.Id]).ToList();
    }

    public Task<List<int>> GetPopularProductIdsAsync(int limit, int? excludeUserId = null)
    {
        var query = context.Products.Where(p => p.IsActive && p.Amount > 0);

        if (excludeUserId.HasValue)
        {
            var uid = excludeUserId.Value;
            query = query.Where(p => !p.ProductOrders.Any(po => po.Order.UserId == uid));
        }

        return query
            .OrderByDescending(p => p.Reviews.Count(r => r.Rating >= 4))
            .ThenByDescending(p => p.Rating)
            .Select(p => p.Id)
            .Take(limit)
            .ToListAsync();
    }

    private static IQueryable<Product> WithDetails(IQueryable<Product> query)
    {
        return query
            .Include(x => x.ProductType)
            .Include(x => x.ProductPhotos.Where(ph => ph.IsMain))
            .Include(p => p.GameInfo)
            .Include(p => p.Reviews);
    }
}