using BoardGamesProject.WebAPI.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace BoardGamesProject.WebAPI.Extensions;

public static class FluentValidationExtensions
{
    public static IServiceCollection AddFluentValidationWithConfigurations(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation()
            .AddFluentValidationClientsideAdapters()
            .AddValidatorsFromAssemblyContaining<GenreValidator>();
        return services;
    }
}