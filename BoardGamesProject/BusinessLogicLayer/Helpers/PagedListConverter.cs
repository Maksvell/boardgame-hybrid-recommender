using AutoMapper;
using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.Helpers;

public class PagedListConverter<TEntity, TDto> 
    : ITypeConverter<PagedList<TEntity>, PagedList<TDto>> 
    where TDto : class
    where TEntity : class
{
    public PagedList<TDto> Convert(PagedList<TEntity> source, PagedList<TDto> destination, ResolutionContext context)
    {
        var items = context.Mapper.Map<List<TDto>>(source);

        return new PagedList<TDto>(items, source.TotalCount, source.CurrentPage, source.PageSize);
    }
}