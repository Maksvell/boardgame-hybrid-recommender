using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;

public interface ICategoryGameService : IBaseService<CategoryGameDto, CategoryGameDto>
{
    Task AddRangeAsync(List<CategoryGameDto> categoryProductDtos);
    Task DeleteItemAsync(CategoryGameDto cgDto);
}