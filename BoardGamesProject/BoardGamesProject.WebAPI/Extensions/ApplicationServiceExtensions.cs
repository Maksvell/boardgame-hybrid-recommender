using BoardGamesProject.WebAPI.Middlewares;
using BusinessLogicLayer.Extensions;
using BusinessLogicLayer.Interfaces.IRecommendationServices;
using BusinessLogicLayer.Services.RecommendationServices;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;

namespace BoardGamesProject.WebAPI.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration config)
    {
        services.AddSingleton(new Stripe.StripeClient(config["Stripe:SecretKey"]));

        services.AddControllers();
        services.AddDbContext<DataContext>(opt =>
        {
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection"));
        });

        services.AddUnitOfWork<DataContext>();

        services.AddAllCustomRepos();

        services.AddAllCustomServices();

        var recommenderOptions = config.GetSection(RecommenderOptions.SectionName).Get<RecommenderOptions>()
            ?? new RecommenderOptions();
        services.AddSingleton(recommenderOptions);
        services.AddHttpClient<IRecommendationClient, RecommendationClient>(client =>
        {
            client.BaseAddress = new Uri(recommenderOptions.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        services.AddFluentValidationWithConfigurations();

        services.AddScoped<JwtCookieMiddleware>();
        services.AddScoped<ExceptionHandlingMiddleware>();

        services.AddEmail(config);

        return services;
    }
}