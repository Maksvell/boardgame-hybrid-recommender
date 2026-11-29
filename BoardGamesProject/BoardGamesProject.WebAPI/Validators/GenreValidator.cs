using BusinessLogicLayer.DTOs.Genre;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class GenreValidator : AbstractValidator<SetGenreDto>
{
    public GenreValidator()
    {
        RuleFor(genre => genre.Name)
            .NotEmpty().WithMessage("Genre name is required.")
            .MinimumLength(3).WithMessage("Genre name must be at least 3 characters long.")
            .MaximumLength(15).WithMessage("Genre name must be at most 15 characters long.")
            .Matches(@"^[a-zA-Z0-9_\s]+$").WithMessage("Genre name can only contain letters, numbers, underscores, and spaces.");
    }
}