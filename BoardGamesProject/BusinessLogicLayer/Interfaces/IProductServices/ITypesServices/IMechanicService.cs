using BusinessLogicLayer.DTOs.Mechanic;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;

public interface IMechanicService : IBaseService<GetMechanicDto, SetMechanicDto>,
    IPaginationService<GetMechanicDto>,
    IUpdateService<SetMechanicDto>
{ }
