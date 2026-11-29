using BusinessLogicLayer.Interfaces.IRecommendationServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

/// <summary>Керування рекомендаційним модулем з адміністративної панелі.</summary>
[Authorize(Policy = "RequireAdminRole")]
public class RecommenderController(IRecommendationClient recommendationClient) : BaseApiController
{
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        var status = await recommendationClient.GetStatusAsync();

        return status == null ? Unavailable() : Ok(status);
    }

    [HttpPost("refit")]
    public async Task<IActionResult> Refit()
    {
        var result = await recommendationClient.RefitAsync();

        return result == null ? Unavailable() : Accepted(result);
    }

    private ObjectResult Unavailable() => StatusCode(StatusCodes.Status503ServiceUnavailable, new ProblemDetails
    {
        Status = StatusCodes.Status503ServiceUnavailable,
        Detail = "Recommender service is unavailable"
    });
}
