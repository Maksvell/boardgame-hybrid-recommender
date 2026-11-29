using BusinessLogicLayer.Services.ProductServices;

namespace BoardGamesProject.Tests.Services;

/// <summary>
/// Фіксація переглядів сторінок ігор як неявного відгуку: повторний перегляд протягом
/// 30 хвилин не записується (вимога FR-11).
/// </summary>
public class ProductViewServiceTests
{
    private const int UserId = 7;
    private const int ProductId = 3;

    private readonly Mock<IUnitOfWork<DataContext>> unitOfWork = new();
    private readonly Mock<IRepository<ProductView>> viewRepo = new();
    private readonly List<ProductView> views = [];

    public ProductViewServiceTests()
    {
        unitOfWork.Setup(u => u.GetRepository<ProductView>(It.IsAny<bool>())).Returns(viewRepo.Object);
        unitOfWork.Setup(u => u.GetRepository<Product>(It.IsAny<bool>())).Returns(new Mock<IProductRepository>().Object);

        // «таблиця» переглядів у пам'яті: предикат сервісу виконується над нею по-справжньому
        viewRepo.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<ProductView, bool>>>()))
            .ReturnsAsync((Expression<Func<ProductView, bool>> p) => views.AsQueryable().Any(p));
        viewRepo.Setup(r => r.AddAsync(It.IsAny<ProductView>()))
            .ReturnsAsync((ProductView v) => { views.Add(v); return v; });
    }

    private ProductViewService CreateService() => new(unitOfWork.Object, Mock.Of<IMapper>(), Mock.Of<IFileStorage>());

    [Fact]
    public async Task RecordView_FirstView_IsSaved()
    {
        await CreateService().RecordViewAsync(UserId, ProductId);

        var view = Assert.Single(views);
        Assert.Equal(UserId, view.UserId);
        Assert.Equal(ProductId, view.ProductId);
    }

    [Fact]
    public async Task RecordView_RepeatedWithin30Minutes_IsIgnored()
    {
        views.Add(new ProductView { UserId = UserId, ProductId = ProductId, ViewedAt = DateTime.UtcNow.AddMinutes(-10) });

        await CreateService().RecordViewAsync(UserId, ProductId);

        Assert.Single(views);
    }

    [Fact]
    public async Task RecordView_RepeatedAfter30Minutes_IsSaved()
    {
        views.Add(new ProductView { UserId = UserId, ProductId = ProductId, ViewedAt = DateTime.UtcNow.AddMinutes(-40) });

        await CreateService().RecordViewAsync(UserId, ProductId);

        Assert.Equal(2, views.Count);
    }

    [Fact]
    public async Task RecordView_OtherGameViewedRecently_DoesNotBlock()
    {
        views.Add(new ProductView { UserId = UserId, ProductId = 99, ViewedAt = DateTime.UtcNow.AddMinutes(-1) });

        await CreateService().RecordViewAsync(UserId, ProductId);

        Assert.Equal(2, views.Count);
    }
}
