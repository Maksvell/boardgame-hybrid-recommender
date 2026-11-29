using BusinessLogicLayer.DTOs.Review;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class SetReviewValidator : AbstractValidator<SetReviewDto>
{
    public SetReviewValidator()
    {
        RuleFor(review => review.UserId)
            .Null().WithMessage("UserId must be null.");

        RuleFor(review => review.ProductId)
            .NotEmpty().WithMessage("Product ID is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Product ID must be at least 1.");

        RuleFor(review => review.Text)
            .Length(2, 1500).WithMessage("Review text must be between 2 and 1500 characters long.")
            .Matches(@"^[a-zA-Z0-9\s.,!?;:()'-]*$").WithMessage("Review text can only contain letters, numbers, and certain punctuation.")
            .When(review => review.Text != null);

        RuleFor(review => review.Rating)
            .NotEmpty().WithMessage("Rating is required.")
            .GreaterThanOrEqualTo(1).WithMessage("Rating must be at least 1.")
            .LessThanOrEqualTo(5).WithMessage("Rating must be at most 5.");

        RuleFor(review => review.Date)
            .Null().WithMessage("Date must be null.");
    }
}