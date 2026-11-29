using BusinessLogicLayer.DTOs.Product;
using DataAccessLayer.Helpers;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class ProductParamsValidator : AbstractValidator<ProductParamsDto>
{
    public ProductParamsValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("PageNumber must be at least 1");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(Constants.MAX_PAGE_SIZE)
            .WithMessage($"PageSize must be between 1 and {Constants.MAX_PAGE_SIZE}");

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(Constants.BASE_MIN_PRICE)
            .WithMessage($"MinPrice must be at least {Constants.BASE_MIN_PRICE}");

        RuleFor(x => x.MaxPrice)
            .LessThanOrEqualTo(Constants.BASE_MAX_PRICE)
            .WithMessage($"MaxPrice cannot exceed {Constants.BASE_MAX_PRICE}")
            .GreaterThanOrEqualTo(x => x.MinPrice)
            .WithMessage("MaxPrice must be greater than or equal to MinPrice");

        RuleFor(x => x.MinAmountOfPlayers)
            .GreaterThanOrEqualTo(Constants.BASE_MIN_AMOUNT_OF_PLAYERS)
            .WithMessage($"MinAmountOfPlayers must be at least {Constants.BASE_MIN_AMOUNT_OF_PLAYERS}");

        RuleFor(x => x.MaxAmountOfPlayers)
            .LessThanOrEqualTo(Constants.BASE_MAX_AMOUNT_OF_PLAYERS)
            .WithMessage($"MaxAmountOfPlayers cannot exceed {Constants.BASE_MAX_AMOUNT_OF_PLAYERS}")
            .GreaterThanOrEqualTo(x => x.MinAmountOfPlayers)
            .WithMessage("MaxAmountOfPlayers must be greater than or equal to MinAmountOfPlayers");

        RuleFor(x => x.MinAge)
            .GreaterThanOrEqualTo(Constants.BASE_MIN_AGE)
            .WithMessage($"MinAge must be at least {Constants.BASE_MIN_AGE}");

        RuleFor(x => x.MaxAge)
            .LessThanOrEqualTo(Constants.BASE_MAX_AGE)
            .WithMessage($"MaxAge cannot exceed {Constants.BASE_MAX_AGE}")
            .GreaterThanOrEqualTo(x => x.MinAge)
            .WithMessage("MaxAge must be greater than or equal to MinAge");

        RuleFor(x => x.OrderBy)
            .Must(value =>
            {
                string[] strings = ["lower-price", "higher-price", "rating", "name"];
                return string.IsNullOrEmpty(value) || strings.Contains(value);
            })
            .WithMessage("OrderBy must be either 'lower-price', 'higher-price', 'rating', or 'name'");
    }
}