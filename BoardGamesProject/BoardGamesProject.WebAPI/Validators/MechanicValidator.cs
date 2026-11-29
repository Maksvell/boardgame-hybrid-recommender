using BusinessLogicLayer.DTOs.Mechanic;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class MechanicValidator : AbstractValidator<SetMechanicDto>
{
    public MechanicValidator()
    {
        RuleFor(m => m.Name)
            .NotEmpty().WithMessage("Mechanic name is required.")
            .MinimumLength(3).WithMessage("Mechanic name must be at least 3 characters long.")
            .MaximumLength(60).WithMessage("Mechanic name must be at most 60 characters long.")
            .Matches(@"^[\p{L}0-9_\s/&()'\-:,.]+$").WithMessage("Mechanic name contains invalid characters.");
    }
}
