using BoardGamesProject.WebAPI.Validators;
using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.DTOs.Product;
using BusinessLogicLayer.DTOs.Recommendation;
using BusinessLogicLayer.DTOs.Review;
using BusinessLogicLayer.DTOs.User;
using FluentValidation.TestHelper;

namespace BoardGamesProject.Tests.Validators;

/// <summary>
/// Перевірка вхідних даних валідаторами FluentValidation: граничні значення
/// (вимоги FR-09, FR-12, FR-17, FR-25, NFR-06).
/// </summary>
public class ValidatorTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void Review_RatingMustBeFrom1To5(int rating, bool valid)
    {
        var result = new SetReviewValidator().TestValidate(new SetReviewDto { ProductId = 1, Rating = rating });

        if (valid) result.ShouldNotHaveValidationErrorFor(r => r.Rating);
        else result.ShouldHaveValidationErrorFor(r => r.Rating);
    }

    [Fact]
    public void Review_UserIdFromClient_IsRejected()
    {
        var result = new SetReviewValidator().TestValidate(new SetReviewDto { ProductId = 1, Rating = 5, UserId = 99 });

        result.ShouldHaveValidationErrorFor(r => r.UserId);
    }

    [Theory]
    [InlineData("Pass123", false)]
    [InlineData("Pass1234", true)]
    [InlineData("Pass1234567890123456", true)]
    [InlineData("Pass12345678901234567", false)]
    public void Register_PasswordLengthFrom8To20(string password, bool valid)
    {
        var dto = new RegisterDto { UserName = "player_1", Password = password, Fullname = "Ivan Petrenko", Email = "ivan@example.com" };

        var result = new RegisterValidator().TestValidate(dto);

        if (valid) result.ShouldNotHaveValidationErrorFor(r => r.Password);
        else result.ShouldHaveValidationErrorFor(r => r.Password);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void Order_PaymentTypeFrom1To4(int paymentType, bool valid)
    {
        var dto = new SetOrderDto
        {
            PaymentType = paymentType,
            DeliveryType = 1,
            ElementsOfOrder = [new SetProductOrderDto { ProductId = 1, Count = 1 }]
        };

        var result = new SetOrderValidator().TestValidate(dto);

        if (valid) result.ShouldNotHaveValidationErrorFor(o => o.PaymentType);
        else result.ShouldHaveValidationErrorFor(o => o.PaymentType);
    }

    [Fact]
    public void Catalog_UnknownSortOrder_IsRejected()
    {
        new ProductParamsValidator().TestValidate(new ProductParamsDto { OrderBy = "random" })
            .ShouldHaveValidationErrorFor(p => p.OrderBy);
    }

    [Fact]
    public void Order_WithoutItems_IsRejected()
    {
        var dto = new SetOrderDto { PaymentType = 1, DeliveryType = 1, ElementsOfOrder = [] };

        new SetOrderValidator().TestValidate(dto).ShouldHaveValidationErrorFor(o => o.ElementsOfOrder);
    }

    [Fact]
    public void Order_ZeroCount_IsRejected()
    {
        var dto = new SetOrderDto
        {
            PaymentType = 1, DeliveryType = 1,
            ElementsOfOrder = [new SetProductOrderDto { ProductId = 1, Count = 0 }]
        };

        Assert.False(new SetOrderValidator().Validate(dto).IsValid);
    }

    [Fact]
    public void Catalog_MaxPriceBelowMinPrice_IsRejected()
    {
        var dto = new ProductParamsDto { MinPrice = 100, MaxPrice = 50 };

        new ProductParamsValidator().TestValidate(dto).ShouldHaveValidationErrorFor(p => p.MaxPrice);
    }

    [Fact]
    public void Catalog_DefaultParameters_AreValid()
    {
        Assert.True(new ProductParamsValidator().Validate(new ProductParamsDto()).IsValid);
    }

    [Theory]
    [InlineData(null, null, 10, true)]
    [InlineData(2, 12, 10, true)]
    [InlineData(0, null, 10, false)]
    [InlineData(21, null, 10, false)]
    [InlineData(null, 100, 10, false)]
    [InlineData(null, null, 51, false)]
    public void Recommendations_ParametersWithinLimits(int? players, int? age, int limit, bool valid)
    {
        var dto = new RecommendationParamsDto { Players = players, Age = age, Limit = limit };

        Assert.Equal(valid, new RecommendationParamsValidator().Validate(dto).IsValid);
    }
}
