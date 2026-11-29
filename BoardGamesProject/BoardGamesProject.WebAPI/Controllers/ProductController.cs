using BusinessLogicLayer.DTOs.GameFile;
using BusinessLogicLayer.DTOs.Product;
using BusinessLogicLayer.DTOs.Recommendation;
using BusinessLogicLayer.Extensions;
using BusinessLogicLayer.Interfaces.IProductServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class ProductController(IProductService productService,
    IProductPhotoService productPhotoService, IProductViewService productViewService) : BaseApiController
{
    #region *** Get methods ***

    [HttpPost("get")]
    public async Task<IActionResult> GetProducts([FromBody] ProductParamsDto productParams)
    {
        var products = await productService.GetPaginatedItemsAsync(productParams);

        return Ok(products.ToSerializable());
    }

    [Authorize]
    [HttpGet("recommendation")]
    public async Task<IActionResult> GetRecomendations([FromQuery] RecommendationParamsDto parameters)
    {
        var products = await productService.GetRecommendationsAsync(User.GetUserId(), parameters);

        return Ok(products);
    }

    [HttpGet("{id:int}/similar")]
    public async Task<IActionResult> GetSimilarProducts(int id, [FromQuery] int limit = 10)
    {
        var products = await productService.GetSimilarAsync(id, Math.Clamp(limit, 1, 50));

        return Ok(products);
    }

    [Authorize]
    [HttpGet("viewed")]
    public async Task<IActionResult> GetRecentlyViewed([FromQuery] int limit = 10)
    {
        var views = await productViewService.GetRecentlyViewedAsync(User.GetUserId(), Math.Clamp(limit, 1, 50));

        return Ok(views);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await productService.GetItemByIdAsync(id);

        // перегляд сторінки товару авторизованим користувачем - неявний відгук для рекомендацій
        if (User.Identity?.IsAuthenticated == true)
        {
            await productViewService.RecordViewAsync(User.GetUserId(), id);
        }

        return Ok(product);
    }

    #endregion

    #region *** Main methods ***

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost()]
    public async Task<IActionResult> AddProduct(SetProductDto productDto)
    {
        await productService.AddProductWithHistoryAsync(productDto, User.GetUserId());

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct([FromRoute] int id, [FromBody] UpdateProductDto productDto)
    {
        await productService.UpdateItemWithHistoryAsync(id, productDto, User.GetUserId());

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await productService.DeleteProductWithHistoryAsync(id, User.GetUserId());

        return Ok();
    }

    #endregion

    #region *** ProductPhoto methods ***

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost("{id:int}/photo")]
    public async Task<IActionResult> AddPhoto(int id, IFormFile file)
    {
        await productPhotoService.AddPhotoWithHistoryAsync(id, User.GetUserId(), file);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("{productId:int}/set-main-photo/{photoId:int}")]
    public async Task<IActionResult> SetMainPhoto(int productId, int photoId)
    {
        await productPhotoService.SetMainPhotoByIdWithHistoryAsync(productId, User.GetUserId(), photoId);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{productId:int}/photo/{photoId:int}")]
    public async Task<IActionResult> DeletePhoto(int productId, int photoId)
    {
        await productPhotoService.DeletePhotoByIdWithHistoryAsync(productId, User.GetUserId(), photoId);

        return Ok();
    }

    #endregion

    #region *** GameFiles methods ***

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost("{id:int}/file")]
    public async Task<IActionResult> AddFile([FromRoute] int id, [FromForm] SetGameFileDto gameFileDto)
    {
        await productService.AddFileAsync(id, gameFileDto);

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("{id:int}/file/{fileId:int}")]
    public async Task<IActionResult> DeleteFile(int id, int fileId)
    {
        await productService.DeleteFileAsync(id, fileId);

        return Ok();
    }

    #endregion

    #region *** Deleted product methods ***

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPost("deleted")]
    public async Task<IActionResult> GetDeletedProducts([FromBody] ProductParamsDto productParams)
    {
        var products = await productService.GetPaginatedItemsAsync(productParams, false);

        return Ok(products);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpGet("deleted/{id:int}")]
    public async Task<IActionResult> GetDeletedProductById(int id)
    {
        var product = await productService.GetItemByIdAsync(id, true);

        return Ok(product);
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpPut("deleted/{id:int}")]
    public async Task<IActionResult> ReturnDeletedProductById(int id)
    {
        await productService.ReturnDeletedProductWithHistoryAsync(id, User.GetUserId());

        return Ok();
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpDelete("deleted/{id:int}")]
    public async Task<IActionResult> DeleteProductCompletly(int id)
    {
        await productService.DeleteProductCompletlyAsync(id);

        return Ok();
    }

    #endregion
}