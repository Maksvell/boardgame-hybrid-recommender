using BusinessLogicLayer.DTOs.Product;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validatorsl;

public class SetProductValidator : AbstractValidator<SetProductDto>
{
    public SetProductValidator()
    {
        RuleFor(product => product.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .Length(4, 50).WithMessage("Product name must be between 4 and 50 characters long.")
            .Matches(@"^[a-zA-Z0-9_\s]+$").WithMessage("Product name can only contain letters, numbers, underscores, and spaces.");

        RuleFor(product => product.Price)
            .NotEmpty().WithMessage("Price is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Price must be at least 1.");

        RuleFor(product => product.ProductTypeId)
            .NotEmpty().WithMessage("ProductTypeId is required.")
            .GreaterThanOrEqualTo(1).WithMessage("ProductTypeId must be at least 1.");

        RuleFor(product => product.Amount)
            .NotNull().WithMessage("Amount is required.")
            .GreaterThanOrEqualTo(0).WithMessage("Amount must be at least 0.");

        RuleFor(product => product.Description)
            .MaximumLength(1500).WithMessage("Description must be at most 1500 characters long.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Description can only contain letters, numbers, and certain punctuation.")
            .When(product => product.Description != null);

        RuleFor(product => product.Publisher)
            .MaximumLength(50).WithMessage("Publisher must be at most 50 characters long.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Publisher can only contain letters, numbers, and certain punctuation.")
            .When(product => product.Publisher != null);

        RuleForEach(product => product.ThemeIds)
            .GreaterThanOrEqualTo(1).WithMessage("Theme ID must be at least 1.");

        RuleFor(product => product.GameInfo)
            .Null().WithMessage("GameInfo must be null when ProductTypeId is not 2.")
            .When(product => product.ProductTypeId != 2);

        When(product => product.GameInfo != null, () =>
        {
            RuleFor(game => game.GameInfo!.MinAmountOfPlayers)
                .GreaterThanOrEqualTo(1).WithMessage("MinAmountOfPlayers must be at least 1.");

            RuleFor(game => game.GameInfo!.MaxAmountOfPlayers)
                .GreaterThanOrEqualTo(1).WithMessage("MaxAmountOfPlayers must be at least 1.")
                .GreaterThanOrEqualTo(game => game.GameInfo!.MinAmountOfPlayers.GetValueOrDefault())
                .WithMessage("MaxAmountOfPlayers must be greater than or equal to MinAmountOfPlayers.")
                .When(game => game.GameInfo!.MinAmountOfPlayers.HasValue);

            RuleFor(game => game.GameInfo!.TimeOfGame)
                .MaximumLength(50).WithMessage("TimeOfGame must be at most 50 characters long.");

            RuleFor(game => game.GameInfo!.AgeLimit)
                .GreaterThanOrEqualTo(0).WithMessage("AgeLimit must be at least 0.");

            RuleFor(game => game.GameInfo!.Author)
                .MaximumLength(50).WithMessage("Author must be at most 50 characters long.")
                .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Author can only contain letters, numbers, and certain punctuation.")
                .When(game => game.GameInfo!.Author != null);

            RuleFor(game => game.GameInfo!.Composition)
                .MaximumLength(1500).WithMessage("Composition must be at most 1500 characters long.")
                .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Composition can only contain letters, numbers, and certain punctuation.")
                .When(game => game.GameInfo!.Composition != null);

            RuleForEach(game => game.GameInfo!.GenreIds)
                .GreaterThanOrEqualTo(1).WithMessage("Genre ID must be at least 1.");

            RuleForEach(game => game.GameInfo!.CategoryIds)
                .GreaterThanOrEqualTo(1).WithMessage("Category ID must be at least 1.");
        });
    }
}