using DataAccessLayer.Data;
using DataAccessLayer.Data.Repositories;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogicLayer.Extensions;

public static class UnitOfWorkServiceCollectionExtensions
{
    public static IServiceCollection AddUnitOfWork<TContext>(this IServiceCollection services) where TContext : DbContext
    {
        services.AddScoped<IUnitOfWork, UnitOfWork<TContext>>();
        services.AddScoped<IUnitOfWork<TContext>, UnitOfWork<TContext>>();
        return services;
    }

    public static IServiceCollection AddCustomRepository<TEntity, TRepository>(this IServiceCollection services)
         where TEntity : class
         where TRepository : class, IRepository<TEntity>
    {
        services.AddScoped<IRepository<TEntity>, TRepository>();

        return services;
    }

    public static IServiceCollection AddAllCustomRepos(this IServiceCollection services)
    {
        services.AddCustomRepository<Product, ProductRepository>();
        services.AddCustomRepository<User, UserRepository>();
        services.AddCustomRepository<Order, OrderRepository>();
        services.AddCustomRepository<Review, ReviewRepository>();

        return services;
    }
}