using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class ThemeController(IThemeService themeService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetThemes([FromQuery] PaginationParams paginationParams)
    {
        var themes = await themeService.GetPaginatedItemsAsync(paginationParams);

        Response.AddPaginationHeader(themes);

        return Ok(themes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTheme(int id)
    {
        var theme = await themeService.GetItemByIdAsync(id);

        return Ok(theme);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddTheme(SetThemeDto themeDto)
    {
        await themeService.AddItemAsync(themeDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTheme(int id, SetThemeDto themeDto)
    {
        await themeService.UpdateItemByIdAsync(id, themeDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTheme(int id)
    {
        await themeService.DeleteItemByIdAsync(id);

        return Ok();
    }
}