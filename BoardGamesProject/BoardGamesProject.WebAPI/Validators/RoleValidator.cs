using BusinessLogicLayer.DTOs.Role;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class RoleValidator : AbstractValidator<SetRoleDto>
{
    public RoleValidator()
    {
        RuleFor(dto => dto.Name)
            .NotEmpty().WithMessage("Name is required.")
            .Length(3, 20).WithMessage("Name must be between 3 and 20 characters.")
            .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Name can only contain letters, numbers, and underscores.");
    }
}
