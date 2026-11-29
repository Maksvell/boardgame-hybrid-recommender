using BusinessLogicLayer.DTOs.Mechanic;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class MechanicGameValidator : AbstractValidator<MechanicGameDto>
{
    public MechanicGameValidator()
    {
        RuleFor(mg => mg.GameInfoId)
            .GreaterThanOrEqualTo(1).WithMessage("GameInfo ID must be at least 1.");

        RuleFor(mg => mg.MechanicId)
            .GreaterThanOrEqualTo(1).WithMessage("Mechanic ID must be at least 1.");
    }
}
