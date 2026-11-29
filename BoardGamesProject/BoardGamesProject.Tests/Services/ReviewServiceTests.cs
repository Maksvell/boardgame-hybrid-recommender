using BusinessLogicLayer.DTOs.Review;
using BusinessLogicLayer.Interfaces.IProductServices;
using BusinessLogicLayer.Services.ReviewServices;

namespace BoardGamesProject.Tests.Services;

/// <summary>
/// Відгуки: один відгук користувача до гри, перерахунок рейтингу, видалення лише власного відгуку
/// (вимоги FR-12, FR-14).
/// </summary>
public class ReviewServiceTests
{
    private const int UserId = 7;
    private const int ProductId = 3;

    private readonly Mock<IUnitOfWork<DataContext>> unitOfWork = new();
    private readonly Mock<IReviewRepository> reviewRepo = new();
    private readonly Mock<IRepository<Reaction>> reactionRepo = new();
    private readonly Mock<IMapper> mapper = new();
    private readonly Mock<IProductService> productService = new();
    private readonly Mock<IFileStorage> storage = new();

    public ReviewServiceTests()
    {
        unitOfWork.Setup(u => u.GetRepository<Review>(It.IsAny<bool>())).Returns(reviewRepo.Object);
        unitOfWork.Setup(u => u.GetRepository<Reaction>(It.IsAny<bool>())).Returns(reactionRepo.Object);
        productService.Setup(s => s.IsProductExistsAsync(ProductId)).ReturnsAsync(true);
        mapper.Setup(m => m.Map<Review>(It.IsAny<object>()))
            .Returns((object src) => new Review { ProductId = ((SetReviewDto)src).ProductId, Rating = ((SetReviewDto)src).Rating });
        reviewRepo.Setup(r => r.AddAsync(It.IsAny<Review>())).ReturnsAsync((Review r) => r);
    }

    private ReviewService CreateService() => new(unitOfWork.Object, mapper.Object, productService.Object, storage.Object);

    private static SetReviewDto Dto(int rating = 5) => new() { ProductId = ProductId, Rating = rating, Text = "Great game" };

    [Fact]
    public async Task AddReview_FirstReview_SavesForCurrentUserAndUpdatesRating()
    {
        reviewRepo.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Review, bool>>>())).ReturnsAsync(false);

        await CreateService().AddReviewByUserAsync(Dto(4), UserId);

        reviewRepo.Verify(r => r.AddAsync(It.Is<Review>(x => x.UserId == UserId && x.Rating == 4)), Times.Once);
        productService.Verify(s => s.UpdateProductRatingByIdAsync(ProductId), Times.Once);
    }

    [Fact]
    public async Task AddReview_SecondReviewForSameGame_ThrowsOnlyOneReview()
    {
        var existing = new List<Review> { new() { UserId = UserId, ProductId = ProductId, Rating = 5 } };
        reviewRepo.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Review, bool>>>()))
            .ReturnsAsync((Expression<Func<Review, bool>> p) => existing.AsQueryable().Any(p));

        await Assert.ThrowsAsync<OnlyOneReviewException>(() => CreateService().AddReviewByUserAsync(Dto(), UserId));
        reviewRepo.Verify(r => r.AddAsync(It.IsAny<Review>()), Times.Never);
    }

    [Fact]
    public async Task AddReview_OtherUsersReviewExists_IsAllowed()
    {
        var existing = new List<Review> { new() { UserId = 99, ProductId = ProductId, Rating = 2 } };
        reviewRepo.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Review, bool>>>()))
            .ReturnsAsync((Expression<Func<Review, bool>> p) => existing.AsQueryable().Any(p));

        await CreateService().AddReviewByUserAsync(Dto(), UserId);

        reviewRepo.Verify(r => r.AddAsync(It.IsAny<Review>()), Times.Once);
    }

    [Fact]
    public async Task AddReview_UnknownGame_ThrowsObjectNotFound()
    {
        productService.Setup(s => s.IsProductExistsAsync(ProductId)).ReturnsAsync(false);

        await Assert.ThrowsAsync<ObjectNotFoundException>(() => CreateService().AddReviewByUserAsync(Dto(), UserId));
    }

    [Fact]
    public async Task DeleteReviewByUser_ForeignReview_ThrowsNoAccess()
    {
        reviewRepo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(new Review { Id = 5, UserId = 99, ProductId = ProductId });

        await Assert.ThrowsAsync<UserHaveNoAccessException>(() => CreateService().DeleteReviewByUserAsync(5, UserId));
        reviewRepo.Verify(r => r.DeleteAsync(It.IsAny<Review>()), Times.Never);
    }

    [Fact]
    public async Task DeleteReviewByUser_OwnReview_DeletesPhotosReviewAndUpdatesRating()
    {
        var review = new Review { Id = 6, UserId = UserId, ProductId = ProductId };
        var photos = new List<ReviewPhoto> { new() { Url = "review-photo/6-1" } };
        reviewRepo.Setup(r => r.GetByIdAsync(6)).ReturnsAsync(review);
        reviewRepo.Setup(r => r.GetAllPhotosForEntityAsync(6)).ReturnsAsync(photos);

        await CreateService().DeleteReviewByUserAsync(6, UserId);

        storage.Verify(s => s.DeleteAsync("review-photo/6-1"), Times.Once);
        reviewRepo.Verify(r => r.DeleteRangePhotosAsync(photos), Times.Once);
        reviewRepo.Verify(r => r.DeleteAsync(review), Times.Once);
        productService.Verify(s => s.UpdateProductRatingByIdAsync(ProductId), Times.Once);
    }

    [Fact]
    public async Task DeleteByModerator_AnyReview_DeletesAndUpdatesRating()
    {
        var review = new Review { Id = 8, UserId = 99, ProductId = ProductId };
        reviewRepo.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(review);

        await CreateService().DeleteItemByIdAsync(8);

        reviewRepo.Verify(r => r.DeleteAsync(review), Times.Once);
        productService.Verify(s => s.UpdateProductRatingByIdAsync(ProductId), Times.Once);
    }
}
