using BusinessLogicLayer.DTOs.Product;
using DataAccessLayer.Entities;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductValidator()
    {
        RuleFor(product => product.Name)
            .MinimumLength(4).WithMessage("Product name must be at least 4 characters long.")
            .MaximumLength(50).WithMessage("Product name must not exceed 50 characters.")
            .Matches(@"^[a-zA-Z0-9_\s]+$").WithMessage("Product name can only contain letters, numbers, underscores, and spaces.")
            .When(product => product.Name != null);

        RuleFor(product => product.Price)
            .GreaterThan(1).WithMessage("Price must be greater than 1.")
            .When(product => product.Price != null);

        RuleFor(product => product.Amount)
            .GreaterThanOrEqualTo(0).WithMessage("Amount must be at least 0.")
            .When(product => product.Amount != null);

        RuleFor(product => product.Description)
            .MaximumLength(1500).WithMessage("Description must not exceed 1500 characters.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Description can only contain letters, numbers, and certain punctuation.")
            .When(product => product.Description != null);

        RuleFor(product => product.Publisher)
            .MaximumLength(50).WithMessage("Publisher must not exceed 50 characters.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Publisher can only contain letters, numbers, and certain punctuation.")
            .When(product => product.Publisher != null);

        RuleFor(product => product.ProductTypeId)
            .GreaterThanOrEqualTo(1).WithMessage("ProductTypeId must be at least 1.")
            .When(product => product.ProductTypeId != null);

        RuleFor(product => product.GameInfo)
            .Null().WithMessage("GameInfo must be null when ProductTypeId is not 2.")
            .When(product => product.ProductTypeId != null && product.ProductTypeId != 2);

        When(product => product.GameInfo != null, () =>
        {
            RuleFor(game => game.GameInfo!.MinAmountOfPlayers)
                .GreaterThan(0).WithMessage("Minimum amount of players must be greater than 0.")
                .When(game => game.GameInfo?.MinAmountOfPlayers != null);

            RuleFor(game => game.GameInfo!.MaxAmountOfPlayers)
                .GreaterThan(0).WithMessage("Maximum amount of players must be greater than 0.")
                .When(game => game.GameInfo?.MaxAmountOfPlayers != null);

            RuleFor(game => game.GameInfo!.TimeOfGame)
                .MaximumLength(20).WithMessage("Time of game must not exceed 20 characters.")
                .When(game => game.GameInfo?.TimeOfGame != null);

            RuleFor(game => game.GameInfo!.AgeLimit)
                .GreaterThanOrEqualTo(0).WithMessage("Age limit must be at least 0.")
                .When(game => game.GameInfo?.AgeLimit != null);

            RuleFor(game => game.GameInfo!.Author)
                .MaximumLength(50).WithMessage("Author must not exceed 50 characters.")
                .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Author can only contain letters, numbers, and certain punctuation.")
                .When(game => game.GameInfo?.Author != null);

            RuleFor(game => game.GameInfo!.Composition)
                .MaximumLength(200).WithMessage("Composition must not exceed 200 characters.")
                .When(game => game.GameInfo?.Composition != null);
        });
    }
}