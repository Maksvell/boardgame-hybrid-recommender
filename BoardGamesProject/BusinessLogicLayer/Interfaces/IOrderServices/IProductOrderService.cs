using BusinessLogicLayer.DTOs.Order;

namespace BusinessLogicLayer.Interfaces.IOrderServices;

public interface IProductOrderService
{
    Task AddItemAsync(SetProductOrderDto dto);
    Task AddRangeAsync(List<SetProductOrderDto> productOrderDtos);
}
