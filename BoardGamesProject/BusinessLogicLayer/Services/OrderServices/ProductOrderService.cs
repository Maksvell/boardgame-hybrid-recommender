using AutoMapper;
using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.Interfaces.IOrderServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.OrderServices;

public class ProductOrderService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IProductOrderService
{
    private readonly IRepository<ProductOrder> productOrderRepo = unitOfWork.GetRepository<ProductOrder>(false);

    public async Task AddItemAsync(SetProductOrderDto dto)
    {
        var productOrder = mapper.Map<ProductOrder>(dto);

        await productOrderRepo.AddAsync(productOrder);
    }

    public async Task AddRangeAsync(List<SetProductOrderDto> productOrderDtos)
    {
        var productOrders = mapper.Map<List<ProductOrder>>(productOrderDtos);

        await productOrderRepo.AddRangeAsync(productOrders);
    }
}
