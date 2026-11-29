using System.Net;
using BoardGamesProject.Tests.TestDoubles;
using BusinessLogicLayer.DTOs.Recommendation;
using BusinessLogicLayer.Services.RecommendationServices;
using Microsoft.Extensions.Logging.Abstractions;

namespace BoardGamesProject.Tests.Services;

/// <summary>
/// HTTP-клієнт рекомендаційного модуля: формування запиту, розбір відповіді, тайм-аут і помилки
/// (вимоги FR-25, FR-27, FR-37, NFR-02, NFR-04, NFR-10). Мережу підмінено заглушкою StubHttpHandler.
/// </summary>
public class RecommendationClientTests
{
    private static RecommendationClient Create(StubHttpHandler handler, RecommenderOptions? options = null) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://recommender.test/") },
            options ?? new RecommenderOptions { DefaultModel = "weighted_hybrid", TimeoutMs = 300 },
            NullLogger<RecommendationClient>.Instance);

    [Fact]
    public async Task Recommendations_BuildsQueryFromParameters()
    {
        var handler = StubHttpHandler.Json("""{"items": []}""");

        await Create(handler).GetRecommendationsAsync(42, new RecommendationParamsDto { Limit = 5, Players = 2, Age = 12 });

        Assert.Equal("http://recommender.test/recommendations/42?k=5&model=weighted_hybrid&players=2&age=12",
            handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task Recommendations_ExplicitModel_OverridesDefault()
    {
        var handler = StubHttpHandler.Json("""{"items": []}""");

        await Create(handler).GetRecommendationsAsync(42, new RecommendationParamsDto { Model = "als" });

        Assert.Contains("model=als", handler.LastRequest!.RequestUri!.Query);
    }

    [Fact]
    public async Task Recommendations_ParsesNumericAndStringIds()
    {
        var handler = StubHttpHandler.Json("""{"model": "weighted_hybrid", "items": [{"item_id": 5, "rank": 1}, {"item_id": "7", "rank": 2}]}""");

        var ids = await Create(handler).GetRecommendationsAsync(1, new RecommendationParamsDto());

        Assert.Equal(new[] { 5, 7 }, ids);
    }

    [Fact]
    public async Task Recommendations_ModuleDoesNotAnswer_ReturnsNullWithinTimeout()
    {
        var client = Create(StubHttpHandler.Hanging(), new RecommenderOptions { TimeoutMs = 200 });
        var started = DateTime.UtcNow;

        var ids = await client.GetRecommendationsAsync(1, new RecommendationParamsDto());

        Assert.Null(ids);
        Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(2), "клієнт має припинити очікування за тайм-аутом");
    }

    [Fact]
    public async Task Recommendations_ServerError_ReturnsNull()
    {
        var ids = await Create(StubHttpHandler.Status(HttpStatusCode.InternalServerError))
            .GetRecommendationsAsync(1, new RecommendationParamsDto());

        Assert.Null(ids);
    }

    [Fact]
    public async Task Recommendations_InvalidJson_ReturnsNull()
    {
        var ids = await Create(StubHttpHandler.Json("not json")).GetRecommendationsAsync(1, new RecommendationParamsDto());

        Assert.Null(ids);
    }

    [Fact]
    public async Task Similar_UsesContentModel()
    {
        var handler = StubHttpHandler.Json("""{"items": [{"item_id": 3}]}""");

        var ids = await Create(handler).GetSimilarAsync(10, 4);

        Assert.Equal("http://recommender.test/similar/10?k=4&model=content", handler.LastRequest!.RequestUri!.ToString());
        Assert.Equal(new[] { 3 }, ids);
    }

    [Fact]
    public async Task Refit_SendsAdminToken_AndParsesResult()
    {
        var handler = StubHttpHandler.Json("""{"started": true, "message": "started"}""", HttpStatusCode.Accepted);
        var client = Create(handler, new RecommenderOptions { AdminToken = "secret" });

        var result = await client.RefitAsync();

        Assert.True(result!.Started);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("secret", handler.LastRequest.Headers.GetValues("X-Admin-Token").Single());
    }

    [Fact]
    public async Task Refit_Rejected_ReturnsNull()
    {
        var result = await Create(StubHttpHandler.Status(HttpStatusCode.Forbidden)).RefitAsync();

        Assert.Null(result);
    }

    [Fact]
    public async Task Status_ParsesModelsResponse()
    {
        var handler = StubHttpHandler.Json("""
            {"default": "weighted_hybrid", "source": "db", "fitted_at": "2026-11-17 10:00:00",
             "refitting": false, "last_refit_error": null, "items": 1000, "users": 2000, "interactions": 150000,
             "models": [{"name": "content", "params": {}}, {"name": "weighted_hybrid", "params": {}}]}
            """);

        var status = await Create(handler).GetStatusAsync();

        Assert.NotNull(status);
        Assert.Equal("weighted_hybrid", status!.DefaultModel);
        Assert.Equal(1000, status.Items);
        Assert.Equal(new[] { "content", "weighted_hybrid" }, status.Models);
    }
}
