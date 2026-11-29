using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.Genre;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class GenreController(IGenreService genreService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetGenres([FromQuery] PaginationParams paginationParams)
    {
        var genres = await genreService.GetPaginatedItemsAsync(paginationParams);

        Response.AddPaginationHeader(genres);

        return Ok(genres);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetGenre(int id)
    {
        var genre = await genreService.GetItemByIdAsync(id);

        return Ok(genre);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddGenre(SetGenreDto genreDto)
    {
        await genreService.AddItemAsync(genreDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateGenre(int id, SetGenreDto genreDto)
    {
        await genreService.UpdateItemByIdAsync(id, genreDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGenre(int id)
    {
        await genreService.DeleteItemByIdAsync(id);

        return Ok();
    }
}