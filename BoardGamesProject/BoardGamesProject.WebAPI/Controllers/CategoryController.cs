using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class CategoryController(ICategoryService categoryService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetCategorys([FromQuery] PaginationParams paginationParams)
    {
        var categorys = await categoryService.GetPaginatedItemsAsync(paginationParams);

        Response.AddPaginationHeader(categorys);

        return Ok(categorys);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await categoryService.GetItemByIdAsync(id);

        return Ok(category);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddCategory(SetCategoryDto categoryDto)
    {
        await categoryService.AddItemAsync(categoryDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, SetCategoryDto categoryDto)
    {
        await categoryService.UpdateItemByIdAsync(id, categoryDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await categoryService.DeleteItemByIdAsync(id);

        return Ok();
    }
}