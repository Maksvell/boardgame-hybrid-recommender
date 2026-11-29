using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.Interfaces.IGenericServices;

public interface IPaginationService<TDto> where TDto : class
{
    Task<PagedList<TDto>> GetPaginatedItemsAsync(PaginationParams paginationParams);
}
