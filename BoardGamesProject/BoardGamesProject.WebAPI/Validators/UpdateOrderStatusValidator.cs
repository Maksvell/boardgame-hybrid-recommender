using BusinessLogicLayer.DTOs.Order;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatusDto>
{
    public UpdateOrderStatusValidator()
    {
        RuleFor(dto => dto.Status)
            .NotEmpty().WithMessage("Order status is required")
            .GreaterThanOrEqualTo(1).WithMessage("Order status must be at least 1.")
            .LessThanOrEqualTo(7).WithMessage("Order status must be at most 7.");
    }
}
