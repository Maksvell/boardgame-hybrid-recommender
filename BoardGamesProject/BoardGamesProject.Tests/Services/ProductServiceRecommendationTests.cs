using BusinessLogicLayer.DTOs.Product;
using BusinessLogicLayer.DTOs.Recommendation;
using BusinessLogicLayer.Interfaces.IHistoryServices;
using BusinessLogicLayer.Interfaces.IProductServices;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using BusinessLogicLayer.Interfaces.IRecommendationServices;
using BusinessLogicLayer.Services.ProductServices;
using Microsoft.Extensions.Logging.Abstractions;

namespace BoardGamesProject.Tests.Services;

/// <summary>
/// Інтеграція з рекомендаційним модулем на боці платформи: порядок рекомендацій і резервний список
/// популярних ігор (вимоги FR-22, FR-26, FR-28, NFR-04). Клієнт модуля підмінено заглушкою.
/// </summary>
public class ProductServiceRecommendationTests
{
    private const int UserId = 7;

    private readonly Mock<IUnitOfWork<DataContext>> unitOfWork = new();
    private readonly Mock<IProductRepository> productRepo = new();
    private readonly Mock<IMapper> mapper = new();
    private readonly Mock<IRecommendationClient> client = new();
    private readonly Dictionary<int, Product> catalog = Enumerable.Range(1, 10)
        .ToDictionary(id => id, id => new Product { Id = id, Name = $"Game {id}", Price = 10m * id });

    public ProductServiceRecommendationTests()
    {
        unitOfWork.Setup(u => u.GetRepository<Product>(It.IsAny<bool>())).Returns(productRepo.Object);

        // як і справжній репозиторій: повертає наявні товари в порядку переданих ідентифікаторів
        productRepo.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IReadOnlyList<int>>()))
            .ReturnsAsync((IReadOnlyList<int> ids) => ids.Where(catalog.ContainsKey).Select(id => catalog[id]).ToList());
        productRepo.Setup(r => r.IsProductExistAsync(It.IsAny<int>()))
            .ReturnsAsync((int id) => catalog.ContainsKey(id));

        mapper.Setup(m => m.Map<List<GetProductDto>>(It.IsAny<object>()))
            .Returns((object src) => ((IEnumerable<Product>)src)
                .Select(p => new GetProductDto { Id = p.Id, Name = p.Name!, Price = p.Price }).ToList());
    }

    private ProductService CreateService() => new(
        unitOfWork.Object, mapper.Object,
        Mock.Of<IThemeProductService>(), Mock.Of<IHistoryService>(),
        Mock.Of<IGameInfoService>(), Mock.Of<IGameFilesService>(), Mock.Of<IFileStorage>(),
        client.Object, NullLogger<ProductService>.Instance);

    private static List<int> Ids(IEnumerable<GetProductDto> list) => list.Select(p => p.Id).ToList();

    [Fact]
    public async Task Recommendations_ModuleAnswered_KeepsModuleOrder()
    {
        client.Setup(c => c.GetRecommendationsAsync(UserId, It.IsAny<RecommendationParamsDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<int> { 3, 1, 2 });

        var result = await CreateService().GetRecommendationsAsync(UserId, new RecommendationParamsDto());

        Assert.Equal(new[] { 3, 1, 2 }, Ids(result));
        productRepo.Verify(r => r.GetPopularProductIdsAsync(It.IsAny<int>(), It.IsAny<int?>()), Times.Never);
    }

    [Fact]
    public async Task Recommendations_ModuleUnavailable_ReturnsPopularGames()
    {
        client.Setup(c => c.GetRecommendationsAsync(UserId, It.IsAny<RecommendationParamsDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<int>?)null);
        productRepo.Setup(r => r.GetPopularProductIdsAsync(10, UserId)).ReturnsAsync(new List<int> { 5, 6, 4 });

        var result = await CreateService().GetRecommendationsAsync(UserId, new RecommendationParamsDto());

        Assert.Equal(new[] { 5, 6, 4 }, Ids(result));
    }

    [Fact]
    public async Task Recommendations_MostIdsMissingInCatalog_ReturnsPopularGames()
    {
        // модуль запущено не на базі платформи: з п'яти ідентифікаторів у каталозі лише один
        client.Setup(c => c.GetRecommendationsAsync(UserId, It.IsAny<RecommendationParamsDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<int> { 1, 501, 502, 503, 504 });
        productRepo.Setup(r => r.GetPopularProductIdsAsync(10, UserId)).ReturnsAsync(new List<int> { 8, 9 });

        var result = await CreateService().GetRecommendationsAsync(UserId, new RecommendationParamsDto());

        Assert.Equal(new[] { 8, 9 }, Ids(result));
    }

    [Fact]
    public async Task Recommendations_FewIdsMissing_DropsOnlyMissingOnes()
    {
        client.Setup(c => c.GetRecommendationsAsync(UserId, It.IsAny<RecommendationParamsDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<int> { 2, 777, 4 });

        var result = await CreateService().GetRecommendationsAsync(UserId, new RecommendationParamsDto());

        Assert.Equal(new[] { 2, 4 }, Ids(result));
    }

    [Fact]
    public async Task Similar_ModuleAnswered_ReturnsSimilarGames()
    {
        client.Setup(c => c.GetSimilarAsync(1, 10, It.IsAny<CancellationToken>())).ReturnsAsync(new List<int> { 4, 2 });

        var result = await CreateService().GetSimilarAsync(1);

        Assert.Equal(new[] { 4, 2 }, Ids(result));
    }

    [Fact]
    public async Task Similar_ModuleUnavailable_ReturnsPopularWithoutCurrentGame()
    {
        client.Setup(c => c.GetSimilarAsync(1, 10, It.IsAny<CancellationToken>())).ReturnsAsync((IReadOnlyList<int>?)null);
        productRepo.Setup(r => r.GetPopularProductIdsAsync(11, null)).ReturnsAsync(new List<int> { 1, 2, 3 });

        var result = await CreateService().GetSimilarAsync(1);

        Assert.Equal(new[] { 2, 3 }, Ids(result));
    }

    [Fact]
    public async Task Similar_UnknownGame_ThrowsObjectNotFound()
    {
        await Assert.ThrowsAsync<ObjectNotFoundException>(() => CreateService().GetSimilarAsync(404));
        client.Verify(c => c.GetSimilarAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
