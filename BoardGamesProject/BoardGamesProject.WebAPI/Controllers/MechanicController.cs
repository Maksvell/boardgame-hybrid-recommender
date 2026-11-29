using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.Mechanic;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class MechanicController(IMechanicService mechanicService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetMechanics([FromQuery] PaginationParams paginationParams)
    {
        var mechanics = await mechanicService.GetPaginatedItemsAsync(paginationParams);

        Response.AddPaginationHeader(mechanics);

        return Ok(mechanics);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMechanic(int id)
    {
        var mechanic = await mechanicService.GetItemByIdAsync(id);

        return Ok(mechanic);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddMechanic(SetMechanicDto mechanicDto)
    {
        await mechanicService.AddItemAsync(mechanicDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMechanic(int id, SetMechanicDto mechanicDto)
    {
        await mechanicService.UpdateItemByIdAsync(id, mechanicDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMechanic(int id)
    {
        await mechanicService.DeleteItemByIdAsync(id);

        return Ok();
    }
}
