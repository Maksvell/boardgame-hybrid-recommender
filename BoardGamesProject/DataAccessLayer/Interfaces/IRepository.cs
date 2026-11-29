using DataAccessLayer.Helpers;
using System.Linq.Expressions;

namespace DataAccessLayer.Interfaces;
public interface IRepository<TEntity> where TEntity : class
{
    Task<PagedList<TEntity>> GetPaginatedDataAsync(PaginationParams paginationParams);

    Task<PagedList<TEntity>> GetPaginatedDataWithFilterAsync(Expression<Func<TEntity, bool>> predicate, PaginationParams paginationParams);

    Task<TEntity?> GetByIdAsync(object id);

    Task<TEntity> AddAsync(TEntity entity);

    Task AddRangeAsync(IEnumerable<TEntity> entities);

    Task UpdateAsync(TEntity entity);

    Task UpdateRangeAsync(IEnumerable<TEntity> entities);

    Task DeleteAsync(TEntity entity);

    Task DeleteRangeAsync(IEnumerable<TEntity> entities);

    Task SaveChangesAsync();

    IQueryable<TEntity> FindBy(Expression<Func<TEntity, bool>> predicate);

    IEnumerable<TEntity> FindEnumerable(Expression<Func<TEntity, bool>> predicate);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);

    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);
}