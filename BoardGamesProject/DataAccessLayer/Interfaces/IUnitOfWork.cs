using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Interfaces;
public interface IUnitOfWork<out TContext> : IUnitOfWork where TContext : DbContext
{
    TContext DbContext { get; }
}

public interface IUnitOfWork
{
    bool SaveChanges();
    Task<bool> SaveChangesAsync();
    IRepository<TEntity> GetRepository<TEntity>(bool hasCustomRepository = true) where TEntity : class;
}
