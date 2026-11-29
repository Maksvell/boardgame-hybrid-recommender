using AutoMapper;
using DataAccessLayer.Data;
using DataAccessLayer.Helpers;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using BusinessLogicLayer.Enums;
using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.DTOs.Product;
using BusinessLogicLayer.Interfaces.IProductServices;
using BusinessLogicLayer.Interfaces.IOrderServices;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Interfaces.IEmailServices;
using BusinessLogicLayer.DTOs.Email;
using System.Net.Mime;

namespace BusinessLogicLayer.Services.OrderServices;

public class OrderService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper,
    IProductOrderService productOrderService, IProductService productService,
    IEmailService emailService) : IOrderService
{
    private readonly IOrderRepository orderRepo = (IOrderRepository)unitOfWork.GetRepository<Order>();
    private readonly IProductRepository productsRepo = (IProductRepository)unitOfWork.GetRepository<Product>();

    public async Task<PagedList<GetOrderDto>> GetPaginatedOrdersAsync(int userId, PaginationParams paginationParams)
    {
        var orders = await orderRepo.GetPaginatedDataAsync(userId, paginationParams);

        var ordersDto = mapper.Map<PagedList<GetOrderDto>>(orders);

        return ordersDto;
    }

    public async Task<PagedList<GetOrderDto>> GetPaginatedItemsAsync(PaginationParams paginationParams)
    {
        var orders = await orderRepo.GetPaginatedDataAsync(paginationParams);

        var ordersDto = mapper.Map<PagedList<GetOrderDto>>(orders);

        return ordersDto;
    }

    public async Task<GetOrderDto> GetItemByIdAsync(int id)
    {
        var order = await orderRepo.GetOrderWithProductsByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Order));

        var orderDto = mapper.Map<GetOrderDto>(order);

        return orderDto;
    }

    public async Task<GetOrderDto> GetItemByIdAsync(int id, int userId)
    {
        var order = await orderRepo.GetOrderWithProductsByIdAsync(id, userId) ?? throw new ObjectNotFoundException(typeof(Order));

        var orderDto = mapper.Map<GetOrderDto>(order);

        return orderDto;
    }

    public async Task AddOrderForUserAsync(SetOrderDto dto, int userId)
    {
        var order = mapper.Map<Order>(dto);

        order.UserId = userId;
        order.Status = (int)OrderStatusEnum.OrderPlaced;
        order.CreationDate = DateTime.UtcNow;
        order.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(Helpers.Constants.TWO_WEEKS).Date;
        order.Price = 0;

        var productIds = new List<int>();

        foreach (var element in dto.ElementsOfOrder)
        {
            productIds.Add(element.ProductId);
        }

        var products = productsRepo.FindEnumerable(entity => productIds.Contains(entity.Id)).ToList();

        var changes = new List<UpdateProductAmountDto>();

        foreach (var element in dto.ElementsOfOrder)
        {
            var product = products.FirstOrDefault(x => x.Id == element.ProductId) ?? throw new ObjectNotFoundException(typeof(Product));

            if (product.Amount < element.Count)
            {
                throw new NotEnoughInStockException(product.Name!);
            }
        }

        foreach (var element in dto.ElementsOfOrder)
        {
            var product = products.First(x => x.Id == element.ProductId);

            var change = new UpdateProductAmountDto
            {
                ProductId = product.Id,
                AmountBefore = product.Amount
            };

            element.Price = product.Price;
            order.Price += product.Price * element.Count;
            product.Amount -= element.Count;

            change.AmountAfter = product.Amount;
            changes.Add(change);
        }

        await productService.UpdateRangeWithHistoryAsync(products, changes, userId);

        var result = await orderRepo.AddAsync(order);

        List<SetProductOrderDto> productOrderDtos = [];

        foreach (var productOrderDto in dto.ElementsOfOrder)
        {
            productOrderDto.OrderId = result.Id;
            productOrderDtos.Add(productOrderDto);
        }

        await productOrderService.AddRangeAsync(productOrderDtos);
    }

    public async Task DeleteOrderByIdAsync(int id, int userId)
    {
        var order = await orderRepo.GetOrderWithProductsByIdAsync(id, userId) ?? throw new ObjectNotFoundException(typeof(Order));

        // доставлене замовлення лише прибирається з історії покупця: товар уже в нього, залишки не повертаються
        if (order.Status == (int)OrderStatusEnum.Delivered)
        {
            await orderRepo.DeleteAsync(order);
            return;
        }

        var productIds = new List<int>();

        foreach (var element in order.ProductOrders)
        {
            productIds.Add(element.ProductId);
        }

        var products = productsRepo.FindEnumerable(entity => productIds.Contains(entity.Id)).ToList();

        var changes = new List<UpdateProductAmountDto>();

        foreach (var item in order.ProductOrders)
        {
            var product = products.FirstOrDefault(x => x.Id == item.ProductId);

            var change = new UpdateProductAmountDto
            {
                ProductId = item.ProductId,
                AmountBefore = product!.Amount
            };

            product!.Amount += item.Count;

            change.AmountAfter = product!.Amount;
            changes.Add(change);
        }

        await productService.UpdateRangeWithHistoryAsync(products, changes, userId);

        await orderRepo.DeleteAsync(order);
    }

    public async Task UpdateOrderStatusByIdAsync(int id, UpdateOrderStatusDto dto)
    {
        var order = await orderRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Order));

        order.Status = dto.Status;

        await orderRepo.UpdateAsync(order);
    }

    public async Task<byte[]> GenerateReceipt(int orderId)
    {
        var order = await orderRepo.GetOrderWithProductsWithUserByIdAsync(orderId) ?? throw new ObjectNotFoundException(typeof(Order));

        return PDFGenerator.GenerateReceiptForUserOrder(order);
    }

    public async Task SendOrderReceiptEmail(int orderId)
    {
        var order = await orderRepo.GetOrderWithProductsWithUserByIdAsync(orderId) ?? throw new ObjectNotFoundException(typeof(Order));

        var file = new EmailAttachmentFileDto()
        {
            Data = new MemoryStream(PDFGenerator.GenerateReceiptForUserOrder(order)),
            IsInline = false,
            Filename = "Order_Receipt",
            ContentType = MediaTypeNames.Application.Pdf
        };

        var fileList = new List<EmailAttachmentFileDto>
        {
            file
        };

        await emailService.SendEmailAsync(order.User.Email!, order, "OrderReceiptContent.cshtml", "Order receipt", fileList);
    }
}