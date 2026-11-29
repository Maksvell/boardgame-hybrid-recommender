using BusinessLogicLayer.DTOs.Theme;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class ThemeProductValidator : AbstractValidator<ThemeProductDto>
{
    public ThemeProductValidator()
    {
        RuleFor(gp => gp.ProductId)
            .NotEmpty().WithMessage("Product ID is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Product ID must be at least 1.");

        RuleFor(gp => gp.ThemeId)
            .NotEmpty().WithMessage("Genre ID is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Genre ID must be at least 1.");
    }
}