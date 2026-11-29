using AutoMapper;
using BusinessLogicLayer.DTOs.Role;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IUserServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BusinessLogicLayer.Services.UserServices;

public class RoleService(IUnitOfWork<DataContext> unitOfWork,
    RoleManager<Role> roleManager, IMapper mapper) : IRoleService
{
    private readonly IRepository<Role> roleRepo = unitOfWork.GetRepository<Role>(false);

    public async Task<PagedList<GetRoleDto>> GetPaginatedItemsAsync(PaginationParams paginationParams)
    {
        var roles = await roleRepo.GetPaginatedDataAsync(paginationParams);

        var rolesDto = mapper.Map<PagedList<GetRoleDto>>(roles);

        return rolesDto;
    }

    public async Task<GetRoleDto> GetItemByIdAsync(int id)
    {
        var role = await roleRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Role));

        var roleDto = mapper.Map<GetRoleDto>(role);

        return roleDto;
    }

    public async Task AddItemAsync(SetRoleDto dto)
    {
        var role = mapper.Map<Role>(dto);

        await roleManager.CreateAsync(role);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var role = await roleManager.FindByIdAsync(id.ToString()) ?? throw new ObjectNotFoundException(typeof(Role));

        await roleManager.DeleteAsync(role);
    }
}
