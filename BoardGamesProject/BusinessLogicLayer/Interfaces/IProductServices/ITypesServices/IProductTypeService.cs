using BusinessLogicLayer.DTOs.ProductType;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;

public interface IProductTypeService : IBaseService<GetProductTypeDto, SetProductTypeDto>,
    IPaginationService<GetProductTypeDto>,
    IUpdateService<SetProductTypeDto>
{ }