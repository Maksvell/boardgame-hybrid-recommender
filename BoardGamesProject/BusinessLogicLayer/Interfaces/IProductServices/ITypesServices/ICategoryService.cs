using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;

public interface ICategoryService : IBaseService<GetCategoryDto, SetCategoryDto>,
    IPaginationService<GetCategoryDto>,
    IUpdateService<SetCategoryDto>
{ }