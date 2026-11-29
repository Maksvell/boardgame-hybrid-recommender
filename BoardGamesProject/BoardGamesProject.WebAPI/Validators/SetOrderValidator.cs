using BusinessLogicLayer.DTOs.Order;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class SetOrderValidator : AbstractValidator<SetOrderDto>
{
    public SetOrderValidator()
    {
        RuleFor(order => order.UserId)
            .Null().WithMessage("UserId must be null.");

        RuleFor(order => order.Status)
            .Null().WithMessage("Status must be null.");

        RuleFor(order => order.CreationDate)
            .Null().WithMessage("Creation date must be null.");

        RuleFor(order => order.EstimatedDeliveryDate)
            .Null().WithMessage("Estimated delivery date must be null.");

        RuleFor(order => order.PaymentType)
            .NotEmpty().WithMessage("Payment type is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Payment type must be at least 1.")
            .LessThanOrEqualTo(4).WithMessage("Payment type must be at most 4.");

        RuleFor(order => order.DeliveryType)
            .NotEmpty().WithMessage("Delivery type is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Delivery type must be at least 1.")
            .LessThanOrEqualTo(4).WithMessage("Delivery type must be at most 4.");

        RuleFor(order => order.Price)
            .Null().WithMessage("Price must be null.");

        RuleFor(order => order.ElementsOfOrder)
            .NotEmpty().WithMessage("Elements of order cannot be empty.");

        RuleForEach(order => order.ElementsOfOrder).SetValidator(new ProductOrderValidator());
    }
}