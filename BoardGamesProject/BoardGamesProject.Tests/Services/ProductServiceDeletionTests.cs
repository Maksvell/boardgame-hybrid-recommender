using BusinessLogicLayer.Interfaces.IHistoryServices;
using BusinessLogicLayer.Interfaces.IProductServices;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using BusinessLogicLayer.Interfaces.IRecommendationServices;
using BusinessLogicLayer.Services.ProductServices;
using Microsoft.Extensions.Logging.Abstractions;

namespace BoardGamesProject.Tests.Services;

/// <summary>
/// Остаточне видалення гри адміністратором (FR-31): разом з товаром видаляються фото,
/// файли гри та її характеристики.
/// </summary>
public class ProductServiceDeletionTests
{
    private readonly Mock<IUnitOfWork<DataContext>> unitOfWork = new();
    private readonly Mock<IProductRepository> productRepo = new();
    private readonly Mock<IGameInfoService> gameInfoService = new();
    private readonly Mock<IGameFilesService> gameFilesService = new();
    private readonly Mock<IHistoryService> historyService = new();
    private readonly Mock<IFileStorage> storage = new();

    public ProductServiceDeletionTests()
    {
        unitOfWork.Setup(u => u.GetRepository<Product>(It.IsAny<bool>())).Returns(productRepo.Object);
    }

    private ProductService CreateService() => new(
        unitOfWork.Object, Mock.Of<IMapper>(),
        Mock.Of<IThemeProductService>(), historyService.Object,
        gameInfoService.Object, gameFilesService.Object, storage.Object,
        Mock.Of<IRecommendationClient>(), NullLogger<ProductService>.Instance);

    [Fact]
    public async Task DeleteCompletely_GameWithFiles_DeletesFilesBeforeGameInfo()
    {
        var file = new GameFiles { Id = 1, Name = "Rules", Url = "game-files/12-1" };
        var gameInfo = new GameInfo { Id = 12, GameFiles = [file] };
        var product = new Product { Id = 5, Name = "Test game", Price = 10m, IsActive = false, GameInfo = gameInfo };
        var photo = new ProductPhoto { Url = "product-photo/5-1" };

        productRepo.Setup(r => r.GetProductByIdAsync(5)).ReturnsAsync(product);
        productRepo.Setup(r => r.GetAllPhotosForEntityAsync(5)).ReturnsAsync(new List<ProductPhoto> { photo });

        // як EF Core: після видалення характеристик навігація товару обнуляється
        gameInfoService.Setup(s => s.DeleteItemByIdAsync(12))
            .Callback(() => product.GameInfo = null)
            .Returns(Task.CompletedTask);

        await CreateService().DeleteProductCompletlyAsync(5);

        gameFilesService.Verify(s => s.DeleteRangeFilesAsync(It.Is<List<GameFiles>>(l => l.Count == 1 && l[0] == file)), Times.Once);
        gameInfoService.Verify(s => s.DeleteItemByIdAsync(12), Times.Once);
        storage.Verify(s => s.DeleteAsync("product-photo/5-1"), Times.Once);
        productRepo.Verify(r => r.DeleteAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteCompletely_ActiveProduct_Throws()
    {
        productRepo.Setup(r => r.GetProductByIdAsync(5))
            .ReturnsAsync(new Product { Id = 5, Name = "Active", Price = 10m, IsActive = true });

        await Assert.ThrowsAsync<ObjectStillActiveException>(() => CreateService().DeleteProductCompletlyAsync(5));

        productRepo.Verify(r => r.DeleteAsync(It.IsAny<Product>()), Times.Never);
    }
}
