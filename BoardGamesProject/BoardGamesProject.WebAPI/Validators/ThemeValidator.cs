using BusinessLogicLayer.DTOs.Theme;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class ThemeValidator : AbstractValidator<SetThemeDto>
{
    public ThemeValidator()
    {
        RuleFor(theme => theme.Name)
            .NotEmpty().WithMessage("Theme name is required.")
            .MinimumLength(3).WithMessage("Theme name must be at least 3 characters long.")
            .MaximumLength(15).WithMessage("Theme name must be at most 15 characters long.")
            .Matches(@"^[a-zA-Z0-9_\s]+$").WithMessage("Theme name can only contain letters, numbers, underscores, and spaces.");
    }
}