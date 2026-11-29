using BusinessLogicLayer.DTOs.User;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(dto => dto.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .Length(3, 20).WithMessage("Username must be between 3 and 20 characters.")
            .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Username can only contain letters, numbers, and underscores.");

        RuleFor(dto => dto.Fullname)
            .NotEmpty().WithMessage("Full name is required.")
            .Length(4, 100).WithMessage("Full name must be between 4 and 100 characters.")
            .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("Full name can only contain letters, numbers, and spaces.");

        RuleFor(dto => dto.Email)
            .NotEmpty().WithMessage("Email is required.")
            .Length(4, 100).WithMessage("Email must be between 4 and 100 characters.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'@-]*$").WithMessage("Email can only contain letters, numbers, and spaces.");

        RuleFor(dto => dto.Password)
            .NotEmpty().WithMessage("Password is required.")
            .Length(8, 20).WithMessage("Password must be between 8 and 20 characters.");
    }
}