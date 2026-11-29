using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data.Repositories;

public class OrderRepository(DataContext context) : Repository<Order>(context), IOrderRepository
{
    public async Task<PagedList<Order>> GetPaginatedDataAsync(int userId, PaginationParams paginationParams)
    {
        var query = context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.ProductOrders)
                .ThenInclude(po => po.Product)
            .AsQueryable();

        query = query.OrderByDescending(x => x.CreationDate);

        return await PagedList<Order>.CreateAsync(query, paginationParams.PageNumber, paginationParams.PageSize);
    }

    public override async Task<PagedList<Order>> GetPaginatedDataAsync(PaginationParams paginationParams)
    {
        var query = context.Orders
            .Include(o => o.ProductOrders)
                .ThenInclude(po => po.Product)
            .AsQueryable();

        query = query.OrderByDescending(x => x.CreationDate);

        return await PagedList<Order>.CreateAsync(query, paginationParams.PageNumber, paginationParams.PageSize);
    }

    public async Task<Order?> GetOrderWithProductsByIdAsync(int id, int userId)
    {
        var order = await context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.ProductOrders)
            .ThenInclude(po => po.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        return order;
    }

    public async Task<Order?> GetOrderWithProductsByIdAsync(int id)
    {
        var order = await context.Orders
            .Include(o => o.ProductOrders)
            .ThenInclude(po => po.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        return order;
    }

    public async Task<Order?> GetOrderWithProductsWithUserByIdAsync(int id)
    {
        var order = await context.Orders
            .Include(o => o.ProductOrders)
            .ThenInclude(po => po.Product)
            .Include(o => o.User)
            .FirstOrDefaultAsync(x => x.Id == id);

        return order;
    }
}
