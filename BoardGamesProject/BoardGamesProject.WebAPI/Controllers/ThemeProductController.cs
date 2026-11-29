using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.Interfaces.IProductServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class ThemeProductController(IThemeProductService themeProductService) : BaseApiController
{
    [Authorize(Policy = "RequireModeratorRole")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetThemeProduct(int id)
    {
        var themeProduct = await themeProductService.GetItemByIdAsync(id);

        return Ok(themeProduct);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddThemeProduct(ThemeProductDto tpDto)
    {
        await themeProductService.AddItemAsync(tpDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("delete")]
    public async Task<IActionResult> DeleteThemeProduct(ThemeProductDto tpDto)
    {
        await themeProductService.DeleteItemAsync(tpDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteThemeProduct(int id)
    {
        await themeProductService.DeleteItemByIdAsync(id);

        return Ok();
    }
}