using BusinessLogicLayer.DTOs.GameFile;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class SetGameFileValidator : AbstractValidator<SetGameFileDto>
{
    public SetGameFileValidator()
    {
        RuleFor(file => file.Name)
            .NotEmpty().WithMessage("File name is required.")
            .MinimumLength(3).WithMessage("File name must be at least 3 characters long.")
            .MaximumLength(50).WithMessage("File name must be at most 50 characters long.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("File name can only contain letters, numbers, and certain punctuation.");
    }
}
