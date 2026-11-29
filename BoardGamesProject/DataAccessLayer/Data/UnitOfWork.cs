using DataAccessLayer.Data.Repositories;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace DataAccessLayer.Data;

public class UnitOfWork<TContext>(TContext context) : IUnitOfWork<TContext> where TContext : DbContext
{
    public TContext DbContext { get; } = context ?? throw new ArgumentNullException(nameof(context));

    private Dictionary<Type, object> _repositories = new();

    public IRepository<TEntity> GetRepository<TEntity>(bool hasCustomRepository = true) where TEntity : class
    {
        if (hasCustomRepository)
        {
            try
            {
                var customRepo = DbContext.GetService<IRepository<TEntity>>();
                if (customRepo != null)
                {
                    return customRepo;
                }
            }
            catch { }
        }

        var typeOfEntity = typeof(TEntity);
        if (!_repositories.ContainsKey(typeOfEntity))
        {
            _repositories[typeOfEntity] = new Repository<TEntity>(DbContext);
        }

        return (IRepository<TEntity>)_repositories[typeOfEntity];
    }

    public bool SaveChanges()
    {
        return DbContext.SaveChanges() > 0;
    }
    public async Task<bool> SaveChangesAsync()
    {
        return await DbContext.SaveChangesAsync() > 0;
    }

    public void Dispose()
    {
        DbContext.Dispose();
    }
}
