using BusinessLogicLayer.DTOs.User;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        RuleFor(user => user.Description)
            .MaximumLength(1500).WithMessage("Description must be at most 1500 characters long.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Description can only contain letters, numbers, and certain punctuation.")
            .When(user => user.Description != null);

        RuleFor(user => user.Interests)
            .MaximumLength(1500).WithMessage("Interests must be at most 1500 characters long.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Interests can only contain letters, numbers, and certain punctuation.")
            .When(user => user.Interests != null);

        RuleFor(user => user.Fullname)
            .NotEmpty().WithMessage("Full name is required.")
            .Length(4, 100).WithMessage("Full name must be between 4 and 100 characters long.")
            .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("Full name can only contain letters, numbers, and spaces.")
            .When(user => user.Fullname != null);
    }
}