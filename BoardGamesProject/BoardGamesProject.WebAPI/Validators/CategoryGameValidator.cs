using BusinessLogicLayer.DTOs.Genre;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class CategoryGameValidator : AbstractValidator<GenreGameDto>
{
    public CategoryGameValidator()
    {
        RuleFor(gp => gp.GameInfoId)
            .NotEmpty().WithMessage("GameInfo ID is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Product ID must be at least 1.");

        RuleFor(gp => gp.GenreId)
            .NotEmpty().WithMessage("Category ID is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Genre ID must be at least 1.");
    }
}