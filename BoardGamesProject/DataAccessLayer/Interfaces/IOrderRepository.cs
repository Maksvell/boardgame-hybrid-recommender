using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;

namespace DataAccessLayer.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<PagedList<Order>> GetPaginatedDataAsync(int userId, PaginationParams paginationParams);
    Task<Order?> GetOrderWithProductsByIdAsync(int id, int userId);
    Task<Order?> GetOrderWithProductsByIdAsync(int id);
    Task<Order?> GetOrderWithProductsWithUserByIdAsync(int id);
}
