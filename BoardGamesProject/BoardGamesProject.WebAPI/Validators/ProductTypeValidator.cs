using BusinessLogicLayer.DTOs.ProductType;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class ProductTypeValidator : AbstractValidator<SetProductTypeDto>
{
    public ProductTypeValidator()
    {
        RuleFor(genre => genre.Name)
            .NotEmpty().WithMessage("ProductType name is required.")
            .MinimumLength(3).WithMessage("ProductType name must be at least 3 characters long.")
            .MaximumLength(15).WithMessage("ProductType name must be at most 15 characters long.")
            .Matches(@"^[a-zA-Z0-9_\s]+$").WithMessage("ProductType name can only contain letters, numbers, underscores, and spaces.");
    }
}