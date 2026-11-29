using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.Review;
using BusinessLogicLayer.Extensions;
using BusinessLogicLayer.Interfaces.IReviewServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class ReviewController(IReviewService reviewService,
    IReviewPhotoService photoService) : BaseApiController
{
    [HttpGet("{productId:int}")]
    public async Task<IActionResult> GetReviewsForProduct(int productId, [FromQuery] ReviewParams reviewParams)
    {
        var reviews = await reviewService.GetPaginatedAndSortedReviewsForProductAsync(productId, reviewParams, User.GetUserId());

        Response.AddPaginationHeader(reviews);

        return Ok(reviews);
    }

    [Authorize]
    [HttpPut("{id:int}/{isPositive:bool}")]
    public async Task<IActionResult> AddReactionToReview(int id, bool isPositive)
    {
        await reviewService.UpdateReactionToReviewAsync(id, isPositive, User.GetUserId());

        return Ok();
    }

    [Authorize]
    [HttpGet("{productId:int}/reviewByUser")]
    public async Task<IActionResult> GetProductReviewByCurrentUser(int productId)
    {
        var review = await reviewService.GetProductReviewByUserAsync(productId, User.GetUserId());

        return Ok(review);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddReview([FromForm] SetReviewDto reviewDto)
    {
        await reviewService.AddReviewByUserAsync(reviewDto, User.GetUserId());

        return Ok();
    }

    [Authorize]
    [HttpPut("{reviewId:int}")]
    public async Task<IActionResult> UpdateReview([FromForm] UpdateReviewDto reviewDto)
    {
        await reviewService.UpdateReviewByUserAsync(reviewDto, User.GetUserId());

        return Ok();
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReviewByUser(int id)
    {
        await reviewService.DeleteReviewByUserAsync(id, User.GetUserId());

        return Ok();
    }

    [Authorize(Policy = "RequireModeratorRole")]
    [HttpDelete("moderation/{id:int}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await reviewService.DeleteItemByIdAsync(id);

        return Ok();
    }

    [Authorize]
    [HttpPost("{reviewId:int}/photo")]
    public async Task<IActionResult> AddPhoto(int reviewId, IFormFile file)
    {
        await photoService.AddReviewPhotoAsync(reviewId, file);

        return Ok();
    }

    [Authorize]
    [HttpDelete("{reviewId:int}/photo/{photoId:int}")]
    public async Task<IActionResult> DeletePhoto(int reviewId, int photoId)
    {
        await photoService.DeleteReviewPhotoByIdAsync(reviewId, photoId);

        return Ok();
    }
}