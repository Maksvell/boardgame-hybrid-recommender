using BusinessLogicLayer.DTOs.Order;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class ProductOrderValidator : AbstractValidator<SetProductOrderDto>
{
    public ProductOrderValidator()
    {
        RuleFor(po => po.ProductId)
            .NotEmpty().WithMessage("Product ID is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Product ID must be at least 1.");

        RuleFor(po => po.OrderId)
            .Null().WithMessage("Order ID must be null.");

        RuleFor(po => po.Count)
            .NotEmpty().WithMessage("Count is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Count must be at least 1.");

        RuleFor(po => po.Price)
            .Null().WithMessage("Price must be null.");
    }
}