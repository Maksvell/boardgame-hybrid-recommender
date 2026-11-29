using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.ProductType;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class ProductTypeController(IProductTypeService productTypeService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetProductTypes([FromQuery] PaginationParams paginationParams)
    {
        var productTypes = await productTypeService.GetPaginatedItemsAsync(paginationParams);

        Response.AddPaginationHeader(productTypes);

        return Ok(productTypes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductType(int id)
    {
        var productType = await productTypeService.GetItemByIdAsync(id);

        return Ok(productType);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddProductType(SetProductTypeDto productTypeDto)
    {
        await productTypeService.AddItemAsync(productTypeDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProductType(int id, SetProductTypeDto productTypeDto)
    {
        await productTypeService.UpdateItemByIdAsync(id, productTypeDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProductType(int id)
    {
        await productTypeService.DeleteItemByIdAsync(id);

        return Ok();
    }
}