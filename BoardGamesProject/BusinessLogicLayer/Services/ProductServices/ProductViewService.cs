using AutoMapper;
using BusinessLogicLayer.DTOs.Product;
using BusinessLogicLayer.DTOs.ProductView;
using BusinessLogicLayer.Interfaces.IProductServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Storage;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogicLayer.Services.ProductServices;

public class ProductViewService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper, IFileStorage storage)
    : IProductViewService
{
    /// <summary>Повторні відкриття сторінки протягом цього інтервалу вважаються одним переглядом.</summary>
    private static readonly TimeSpan DeduplicationWindow = TimeSpan.FromMinutes(30);

    private readonly IRepository<ProductView> viewRepo = unitOfWork.GetRepository<ProductView>(false);
    private readonly IProductRepository productsRepo = (IProductRepository)unitOfWork.GetRepository<Product>();

    public async Task RecordViewAsync(int userId, int productId)
    {
        var since = DateTime.UtcNow - DeduplicationWindow;

        if (await viewRepo.AnyAsync(v => v.UserId == userId && v.ProductId == productId && v.ViewedAt >= since))
            return;

        await viewRepo.AddAsync(new ProductView
        {
            UserId = userId,
            ProductId = productId,
            ViewedAt = DateTime.UtcNow
        });
    }

    public async Task<List<GetProductViewDto>> GetRecentlyViewedAsync(int userId, int limit = 10)
    {
        var lastViews = await viewRepo.FindBy(v => v.UserId == userId)
            .GroupBy(v => v.ProductId)
            .Select(g => new { ProductId = g.Key, ViewedAt = g.Max(v => v.ViewedAt) })
            .OrderByDescending(x => x.ViewedAt)
            .Take(limit)
            .ToListAsync();

        var products = await productsRepo.GetProductsByIdsAsync(lastViews.Select(v => v.ProductId).ToList());
        var byId = products.ToDictionary(p => p.Id);

        var result = new List<GetProductViewDto>();
        foreach (var view in lastViews.Where(v => byId.ContainsKey(v.ProductId)))
        {
            var dto = mapper.Map<GetProductDto>(byId[view.ProductId]);
            if (!string.IsNullOrEmpty(dto.MainPhoto?.Url)) dto.MainPhoto.Url = storage.GetUrl(dto.MainPhoto.Url);
            result.Add(new GetProductViewDto { ViewedAt = view.ViewedAt, Product = dto });
        }

        return result;
    }
}
