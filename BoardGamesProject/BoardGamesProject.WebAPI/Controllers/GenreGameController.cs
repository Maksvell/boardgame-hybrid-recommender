using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.DTOs.Genre;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using BusinessLogicLayer.Services.ProductServices.GameInfoServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class GenreGameController(IGenreGameService genreGameService) : BaseApiController
{
    [Authorize(Policy = "RequireModeratorRole")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetGenreGame(int id)
    {
        var genreGame = await genreGameService.GetItemByIdAsync(id);

        return Ok(genreGame);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddGenreGame(GenreGameDto ggDto)
    {
        await genreGameService.AddItemAsync(ggDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("delete")]
    public async Task<IActionResult> DeleteGenreGame(GenreGameDto ggDto)
    {
        await genreGameService.DeleteItemAsync(ggDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGenreGame(int id)
    {
        await genreGameService.DeleteItemByIdAsync(id);

        return Ok();
    }
}