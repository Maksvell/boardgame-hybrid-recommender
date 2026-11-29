using BusinessLogicLayer.Interfaces.IHistoryServices;
using BusinessLogicLayer.Interfaces.IOrderServices;
using BusinessLogicLayer.Interfaces.IProductServices;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using BusinessLogicLayer.Interfaces.IReviewServices;
using BusinessLogicLayer.Interfaces.IUserServices;
using BusinessLogicLayer.Services.HistoryServices;
using BusinessLogicLayer.Services.OrderServices;
using BusinessLogicLayer.Services.ProductServices;
using BusinessLogicLayer.Services.ProductServices.GameInfoServices;
using BusinessLogicLayer.Services.ProductServices.TypesServices;
using BusinessLogicLayer.Services.ReviewServices;
using BusinessLogicLayer.Services.UserServices;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogicLayer.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddAllCustomServices(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IGenreService, GenreService>();
        services.AddScoped<IHistoryService, HistoryService>();
        services.AddScoped<IGenreGameService, GenreGameService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IProductOrderService, ProductOrderService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IReviewPhotoService, ReviewPhotoService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IThemeService, ThemeService>();
        services.AddScoped<IThemeProductService, ThemeProductService>();
        services.AddScoped<IProductTypeService, ProductTypeService>();
        services.AddScoped<ICategoryService, CategoryServices>();
        services.AddScoped<ICategoryGameService, CategoryGameService>();
        services.AddScoped<IGameInfoService, GameInfoService>();
        services.AddScoped<IProductPhotoService, ProductPhotoService>();
        services.AddScoped<IUserPhotoService, UserPhotoService>();
        services.AddScoped<IGameFilesService, GameFilesService>();
        services.AddScoped<ICheckoutService, CheckoutService>();
        services.AddScoped<IMechanicService, MechanicService>();
        services.AddScoped<IMechanicGameService, MechanicGameService>();
        services.AddScoped<IProductViewService, ProductViewService>();

        return services;
    }
}