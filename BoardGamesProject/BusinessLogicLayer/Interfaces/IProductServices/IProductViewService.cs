using BusinessLogicLayer.DTOs.ProductView;

namespace BusinessLogicLayer.Interfaces.IProductServices;

public interface IProductViewService
{
    Task RecordViewAsync(int userId, int productId);
    Task<List<GetProductViewDto>> GetRecentlyViewedAsync(int userId, int limit = 10);
}
