using BusinessLogicLayer.DTOs.Genre;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class GenreGameValidator : AbstractValidator<GenreGameDto>
{
    public GenreGameValidator()
    {
        RuleFor(gp => gp.GameInfoId)
            .NotEmpty().WithMessage("GameInfo ID is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Product ID must be at least 1.");

        RuleFor(gp => gp.GenreId)
            .NotEmpty().WithMessage("Genre ID is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Genre ID must be at least 1.");
    }
}