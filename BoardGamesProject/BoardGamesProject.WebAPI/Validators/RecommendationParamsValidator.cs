using BusinessLogicLayer.DTOs.Recommendation;
using FluentValidation;

namespace BoardGamesProject.WebAPI.Validators;

public class RecommendationParamsValidator : AbstractValidator<RecommendationParamsDto>
{
    public RecommendationParamsValidator()
    {
        RuleFor(p => p.Limit).InclusiveBetween(1, 50);
        RuleFor(p => p.Players).InclusiveBetween(1, 20).When(p => p.Players.HasValue);
        RuleFor(p => p.Age).InclusiveBetween(0, 99).When(p => p.Age.HasValue);
    }
}
