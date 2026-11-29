using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers
{
    public class CategoryGameController(ICategoryGameService categoryGameService) : BaseApiController
    {
        [Authorize(Policy = "RequireModeratorRole")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryGame(int id)
        {
            var categoryGame = await categoryGameService.GetItemByIdAsync(id);

            return Ok(categoryGame);
        }

        [Authorize(Policy = "RequireModeratorRole")]
        [HttpPost()]
        public async Task<IActionResult> AddCategoryGame(CategoryGameDto cgDto)
        {
            await categoryGameService.AddItemAsync(cgDto);

            return Ok();
        }

        [Authorize(Policy = "RequireModeratorRole")]
        [HttpPut("delete")]
        public async Task<IActionResult> DeleteCategoryGame(CategoryGameDto tpDto)
        {
            await categoryGameService.DeleteItemAsync(tpDto);

            return Ok();
        }

        [Authorize(Policy = "RequireModeratorRole")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategoryGame(int id)
        {
            await categoryGameService.DeleteItemByIdAsync(id);

            return Ok();
        }
    }
}