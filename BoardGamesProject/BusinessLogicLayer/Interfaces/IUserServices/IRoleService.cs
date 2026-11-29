using BusinessLogicLayer.DTOs.Role;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IUserServices;

public interface IRoleService : IBaseService<GetRoleDto, SetRoleDto>,
    IPaginationService<GetRoleDto>
{
}