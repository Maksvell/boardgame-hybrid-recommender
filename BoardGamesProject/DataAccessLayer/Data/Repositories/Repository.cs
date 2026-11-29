using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccessLayer.Data.Repositories;
public class Repository<TEntity> : IRepository<TEntity> where TEntity: class 
{
    public DbContext DbContext { get; }
    public DbSet<TEntity> DbSet { get; }

    public Repository(DbContext context)
    {
        DbContext = context ?? throw new ArgumentNullException(nameof(context));
        DbSet = DbContext.Set<TEntity>();
    }

    public virtual async Task<PagedList<TEntity>> GetPaginatedDataAsync(PaginationParams paginationParams)
    {
        var query = DbSet.AsQueryable();

        return await PagedList<TEntity>.CreateAsync(query, paginationParams.PageNumber, paginationParams.PageSize);
    }

    public virtual async Task<PagedList<TEntity>> GetPaginatedDataWithFilterAsync(Expression<Func<TEntity, bool>> predicate, PaginationParams paginationParams)
    {
        var query = DbSet.AsQueryable()
            .Where(predicate);

        return await PagedList<TEntity>.CreateAsync(query, paginationParams.PageNumber, paginationParams.PageSize);
    }

    public virtual async Task<TEntity?> GetByIdAsync(object id) => await DbSet.FindAsync(id);

    public virtual async Task<TEntity> AddAsync(TEntity entity)
    {
        var item = (await DbSet.AddAsync(entity)).Entity;
        await DbContext.SaveChangesAsync();
        return item;
    }

    public virtual async Task AddRangeAsync(IEnumerable<TEntity> entities)
    {
        await DbSet.AddRangeAsync(entities);
        await DbContext.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(TEntity entity)
    {
        DbSet.Remove(entity);
        await DbContext.SaveChangesAsync();
    }

    public virtual async Task DeleteRangeAsync(IEnumerable<TEntity> entities)
    {
        DbSet.RemoveRange(entities);
        await DbContext.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(TEntity entity)
    {
        DbSet.Update(entity);
        await DbContext.SaveChangesAsync();
    }

    public virtual async Task UpdateRangeAsync(IEnumerable<TEntity> entities)
    {
        DbSet.UpdateRange(entities);
        await DbContext.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await DbContext.SaveChangesAsync();
    }

    public virtual IQueryable<TEntity> FindBy(Expression<Func<TEntity, bool>> predicate) => DbSet.AsQueryable().Where(predicate);

    public virtual IEnumerable<TEntity> FindEnumerable(Expression<Func<TEntity, bool>> predicate) => DbSet.Where(predicate);

    public virtual async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate) => await DbSet.AnyAsync(predicate);

    public virtual Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate) => DbSet.FirstOrDefaultAsync(predicate);
}