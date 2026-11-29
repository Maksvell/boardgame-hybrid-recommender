using BusinessLogicLayer.DTOs.User;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class UpdateUserRoleValidator : AbstractValidator<UpdateUserRoleDto>
{
    public UpdateUserRoleValidator()
    {
        RuleFor(dto => dto.Role)
            .NotEmpty().WithMessage("Role name is required.");
    }
}