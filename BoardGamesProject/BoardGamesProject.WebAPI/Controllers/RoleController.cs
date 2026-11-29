using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.Role;
using BusinessLogicLayer.Interfaces.IUserServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

[Authorize(Policy = "RequireAdminRole")]
public class RoleController(IRoleService roleService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetRoles([FromQuery] PaginationParams paginationParams)
    {
        var roles = await roleService.GetPaginatedItemsAsync(paginationParams);

        Response.AddPaginationHeader(roles);

        return Ok(roles);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRole(int id)
    {
        var role = await roleService.GetItemByIdAsync(id);

        return Ok(role);
    }

    [HttpPost]
    public async Task<IActionResult> AddRole(SetRoleDto roleDto)
    {
        await roleService.AddItemAsync(roleDto);

        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRole(int id)
    {
        await roleService.DeleteItemByIdAsync(id);

        return Ok();
    }
}
