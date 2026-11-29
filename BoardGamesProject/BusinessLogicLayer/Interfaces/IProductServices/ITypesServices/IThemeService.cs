using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;

public interface IThemeService : IBaseService<GetThemeDto, SetThemeDto>,
    IPaginationService<GetThemeDto>,
    IUpdateService<SetThemeDto>
{ }