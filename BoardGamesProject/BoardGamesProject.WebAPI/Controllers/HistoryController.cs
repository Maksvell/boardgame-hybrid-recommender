using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.Interfaces.IHistoryServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

[Authorize(Policy = "RequireAdminRole")]
public class HistoryController(IHistoryService historyService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetPaginatedHistory([FromQuery] PaginationParams paginationParams)
    {
        var history = await historyService.GetPaginatedItemsAsync(paginationParams);

        Response.AddPaginationHeader(history);

        return Ok(history);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetHistoryById(int id)
    {
        var history = await historyService.GetItemByIdAsync(id);

        return Ok(history);
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteHistory(int id)
    {
        await historyService.DeleteItemByIdAsync(id);

        return Ok();
    }
}