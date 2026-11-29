using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices;

public interface IThemeProductService : IBaseService<ThemeProductDto, ThemeProductDto>
{
    Task AddRangeAsync(List<ThemeProductDto> themeProductDtos);
    Task DeleteItemAsync(ThemeProductDto tpDto);
}