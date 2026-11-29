using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.User;
using BusinessLogicLayer.Extensions;
using BusinessLogicLayer.Interfaces.IUserServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class UserController(IUserService userService) : BaseApiController
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetPaginatedUsers([FromQuery] UserParams userParams)
    {
        var users = await userService.GetPaginatedUsersAsync(userParams);

        // адресу пошти інших користувачів бачить лише персонал
        if (!IsStaff())
        {
            foreach (var user in users) user.Email = string.Empty;
        }

        Response.AddPaginationHeader(users);

        return Ok(users);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpGet("roles")]
    public async Task<IActionResult> GetPaginatedUsersWithRoles([FromQuery] UserParams userParams)
    {
        var users = await userService.GetPaginatedUsersWtihRolesAsync(userParams);

        Response.AddPaginationHeader(users);

        return Ok(users);
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUserInfoById(int id)
    {
        var user = await userService.GetUserByIdAsync(id);

        if (!IsStaff() && User.GetUserId() != id) user.Email = string.Empty;

        return Ok(user);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpGet("{id:int}/roles")]
    public async Task<IActionResult> GetUserWithRoles(int id)
    {
        var user = await userService.GetUserWithRolesByIdAsync(id);

        return Ok(user);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpGet("{username}/roles")]
    public async Task<IActionResult> GetUserByUsername(string username)
    {
        var user = await userService.GetUserWithRolesByUsernameAsync(username);

        return Ok(user);
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUserRoles(int id, UpdateUserRoleDto roleUpdateDto)
    {
        await userService.UpdateUserRoleAsync(id, roleUpdateDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        await userService.DeleteUserAsync(id);

        return Ok();
    }

    private bool IsStaff() => User.IsInRole("Admin") || User.IsInRole("Moderator");
}
