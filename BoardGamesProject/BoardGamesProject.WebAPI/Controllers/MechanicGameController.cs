using BusinessLogicLayer.DTOs.Mechanic;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class MechanicGameController(IMechanicGameService mechanicGameService) : BaseApiController
{
    [Authorize(Policy = "RequireModeratorRole")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMechanicGame(int id)
    {
        var mechanicGame = await mechanicGameService.GetItemByIdAsync(id);

        return Ok(mechanicGame);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddMechanicGame(MechanicGameDto mgDto)
    {
        await mechanicGameService.AddItemAsync(mgDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("delete")]
    public async Task<IActionResult> DeleteMechanicGame(MechanicGameDto mgDto)
    {
        await mechanicGameService.DeleteItemAsync(mgDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMechanicGame(int id)
    {
        await mechanicGameService.DeleteItemByIdAsync(id);

        return Ok();
    }
}
