using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.DTOs.Product;
using BusinessLogicLayer.Enums;
using BusinessLogicLayer.Interfaces.IEmailServices;
using BusinessLogicLayer.Interfaces.IOrderServices;
using BusinessLogicLayer.Interfaces.IProductServices;
using BusinessLogicLayer.Services.OrderServices;

namespace BoardGamesProject.Tests.Services;

/// <summary>
/// Оформлення й скасування замовлення: перевірка наявності, списання й повернення залишків
/// (вимоги FR-17, FR-18, FR-21, FR-34). Репозиторії та сервіси підмінено об'єктами Moq.
/// </summary>
public class OrderServiceTests
{
    private const int UserId = 7;

    private readonly Mock<IUnitOfWork<DataContext>> unitOfWork = new();
    private readonly Mock<IOrderRepository> orderRepo = new();
    private readonly Mock<IProductRepository> productRepo = new();
    private readonly Mock<IMapper> mapper = new();
    private readonly Mock<IProductOrderService> productOrderService = new();
    private readonly Mock<IProductService> productService = new();
    private readonly Mock<IEmailService> emailService = new();
    private readonly List<Product> products =
    [
        new Product { Id = 1, Name = "Catan", Price = 40m, Amount = 5 },
        new Product { Id = 2, Name = "Pandemic", Price = 35m, Amount = 1 }
    ];

    public OrderServiceTests()
    {
        unitOfWork.Setup(u => u.GetRepository<Order>(It.IsAny<bool>())).Returns(orderRepo.Object);
        unitOfWork.Setup(u => u.GetRepository<Product>(It.IsAny<bool>())).Returns(productRepo.Object);

        // репозиторій товарів працює зі списком у пам'яті, предикат виконується по-справжньому
        productRepo.Setup(r => r.FindEnumerable(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns((Expression<Func<Product, bool>> predicate) => products.Where(predicate.Compile()));

        mapper.Setup(m => m.Map<Order>(It.IsAny<object>())).Returns(() => new Order { Price = 0 });
        orderRepo.Setup(r => r.AddAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order o) => { o.Id = 100; return o; });
    }

    private OrderService CreateService() =>
        new(unitOfWork.Object, mapper.Object, productOrderService.Object, productService.Object, emailService.Object);

    private static SetOrderDto Order(params (int productId, int count)[] items) => new()
    {
        PaymentType = (int)PaymentTypeEnum.CreditCard,
        DeliveryType = (int)DeliveryTypeEnum.Standard,
        ElementsOfOrder = items.Select(i => new SetProductOrderDto { ProductId = i.productId, Count = i.count }).ToList()
    };

    [Fact]
    public async Task AddOrder_EnoughStock_DecreasesAmountsAndComputesPrice()
    {
        await CreateService().AddOrderForUserAsync(Order((1, 2), (2, 1)), UserId);

        Assert.Equal(3, products[0].Amount);
        Assert.Equal(0, products[1].Amount);
        orderRepo.Verify(r => r.AddAsync(It.Is<Order>(o =>
            o.UserId == UserId && o.Price == 115m && o.Status == (int)OrderStatusEnum.OrderPlaced)), Times.Once);
    }

    [Fact]
    public async Task AddOrder_EnoughStock_WritesStockChangesToHistory()
    {
        await CreateService().AddOrderForUserAsync(Order((1, 2)), UserId);

        productService.Verify(s => s.UpdateRangeWithHistoryAsync(
            It.IsAny<List<Product>>(),
            It.Is<List<UpdateProductAmountDto>>(c => c.Count == 1 && c[0].AmountBefore == 5 && c[0].AmountAfter == 3),
            UserId), Times.Once);
    }

    [Fact]
    public async Task AddOrder_SavesOrderItemsWithPriceAtOrderTime()
    {
        await CreateService().AddOrderForUserAsync(Order((1, 2), (2, 1)), UserId);

        productOrderService.Verify(s => s.AddRangeAsync(It.Is<List<SetProductOrderDto>>(items =>
            items.Count == 2 && items.All(i => i.OrderId == 100) && items[0].Price == 40m && items[1].Price == 35m)),
            Times.Once);
    }

    [Fact]
    public async Task AddOrder_NotEnoughStock_ThrowsAndChangesNothing()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<NotEnoughInStockException>(() =>
            service.AddOrderForUserAsync(Order((1, 1), (2, 2)), UserId));

        Assert.Equal(5, products[0].Amount);
        Assert.Equal(1, products[1].Amount);
        orderRepo.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Never);
        productService.Verify(s => s.UpdateRangeWithHistoryAsync(
            It.IsAny<List<Product>>(), It.IsAny<List<UpdateProductAmountDto>>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task AddOrder_UnknownProduct_ThrowsObjectNotFound()
    {
        await Assert.ThrowsAsync<ObjectNotFoundException>(() =>
            CreateService().AddOrderForUserAsync(Order((99, 1)), UserId));
    }

    [Fact]
    public async Task DeleteOrder_NotDelivered_ReturnsStockAndDeletesOrder()
    {
        var order = new Order
        {
            Id = 10, UserId = UserId, Price = 80m, Status = (int)OrderStatusEnum.OrderPlaced,
            ProductOrders = [new ProductOrder { ProductId = 1, Count = 2 }]
        };
        orderRepo.Setup(r => r.GetOrderWithProductsByIdAsync(10, UserId)).ReturnsAsync(order);

        await CreateService().DeleteOrderByIdAsync(10, UserId);

        Assert.Equal(7, products[0].Amount);
        orderRepo.Verify(r => r.DeleteAsync(order), Times.Once);
        productService.Verify(s => s.UpdateRangeWithHistoryAsync(
            It.IsAny<List<Product>>(),
            It.Is<List<UpdateProductAmountDto>>(c => c[0].AmountBefore == 5 && c[0].AmountAfter == 7),
            UserId), Times.Once);
    }

    [Fact]
    public async Task DeleteOrder_Delivered_DeletesOnceWithoutReturningStock()
    {
        var order = new Order
        {
            Id = 11, UserId = UserId, Price = 40m, Status = (int)OrderStatusEnum.Delivered,
            ProductOrders = [new ProductOrder { ProductId = 1, Count = 1 }]
        };
        orderRepo.Setup(r => r.GetOrderWithProductsByIdAsync(11, UserId)).ReturnsAsync(order);

        await CreateService().DeleteOrderByIdAsync(11, UserId);

        Assert.Equal(5, products[0].Amount);
        orderRepo.Verify(r => r.DeleteAsync(order), Times.Once);
        productService.Verify(s => s.UpdateRangeWithHistoryAsync(
            It.IsAny<List<Product>>(), It.IsAny<List<UpdateProductAmountDto>>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteOrder_OfAnotherUser_ThrowsObjectNotFound()
    {
        orderRepo.Setup(r => r.GetOrderWithProductsByIdAsync(12, UserId)).ReturnsAsync((Order?)null);

        await Assert.ThrowsAsync<ObjectNotFoundException>(() => CreateService().DeleteOrderByIdAsync(12, UserId));
        orderRepo.Verify(r => r.DeleteAsync(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task UpdateOrderStatus_SavesNewStatus()
    {
        var order = new Order { Id = 13, Price = 10m, Status = (int)OrderStatusEnum.OrderPlaced };
        orderRepo.Setup(r => r.GetByIdAsync(13)).ReturnsAsync(order);

        await CreateService().UpdateOrderStatusByIdAsync(13, new UpdateOrderStatusDto { Status = (int)OrderStatusEnum.Shipped });

        orderRepo.Verify(r => r.UpdateAsync(It.Is<Order>(o => o.Status == (int)OrderStatusEnum.Shipped)), Times.Once);
    }
}
