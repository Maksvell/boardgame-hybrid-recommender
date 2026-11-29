using BusinessLogicLayer.DTOs.Category;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class CategoryValidator : AbstractValidator<SetCategoryDto>
{
    public CategoryValidator()
    {
        RuleFor(category => category.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MinimumLength(3).WithMessage("Category name must be at least 3 characters long.")
            .MaximumLength(15).WithMessage("Category name must be at most 15 characters long.")
            .Matches(@"^[a-zA-Z0-9_\s]+$").WithMessage("Category name can only contain letters, numbers, underscores, and spaces.");
    }
}