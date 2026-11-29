using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.Interfaces.IGenericServices;
using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.Interfaces.IOrderServices;

public interface IOrderService : IPaginationService<GetOrderDto>
{
    Task<PagedList<GetOrderDto>> GetPaginatedOrdersAsync(int userId, PaginationParams paginationParams);
    Task<GetOrderDto> GetItemByIdAsync(int id);
    Task<GetOrderDto> GetItemByIdAsync(int id, int userId);
    Task AddOrderForUserAsync(SetOrderDto dto, int userId);
    Task DeleteOrderByIdAsync(int id, int userId);
    Task UpdateOrderStatusByIdAsync(int id, UpdateOrderStatusDto dto);
    Task<byte[]> GenerateReceipt(int orderId);
    Task SendOrderReceiptEmail(int orderId);
}
