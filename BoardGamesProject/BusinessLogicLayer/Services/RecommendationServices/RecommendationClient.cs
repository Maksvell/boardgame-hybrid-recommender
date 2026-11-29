using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using BusinessLogicLayer.DTOs.Recommendation;
using BusinessLogicLayer.Interfaces.IRecommendationServices;
using Microsoft.Extensions.Logging;

namespace BusinessLogicLayer.Services.RecommendationServices;

public class RecommendationClient(HttpClient httpClient, RecommenderOptions options,
    ILogger<RecommendationClient> logger) : IRecommendationClient
{
    public Task<IReadOnlyList<int>?> GetRecommendationsAsync(int userId, RecommendationParamsDto p,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string> { $"k={p.Limit}" };
        var model = p.Model ?? options.DefaultModel;
        if (!string.IsNullOrWhiteSpace(model)) query.Add($"model={Uri.EscapeDataString(model)}");
        if (p.Players.HasValue) query.Add($"players={p.Players.Value}");
        if (p.Age.HasValue) query.Add($"age={p.Age.Value}");

        return GetIdsAsync($"recommendations/{userId}?{string.Join('&', query)}", cancellationToken);
    }

    public Task<IReadOnlyList<int>?> GetSimilarAsync(int productId, int limit,
        CancellationToken cancellationToken = default)
    {
        return GetIdsAsync($"similar/{productId}?k={limit}&model=content", cancellationToken);
    }

    private async Task<IReadOnlyList<int>?> GetIdsAsync(string url, CancellationToken cancellationToken)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(options.TimeoutMs);
        try
        {
            var response = await httpClient.GetFromJsonAsync<RecommenderResponse>(url, cts.Token);
            return response?.Items.Select(i => i.ItemId.ValueKind == System.Text.Json.JsonValueKind.Number
                ? i.ItemId.GetInt32()
                : int.Parse(i.ItemId.GetString() ?? string.Empty, CultureInfo.InvariantCulture)).ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException
                                       or System.Text.Json.JsonException or FormatException)
        {
            // модуль недоступний або не встиг відповісти - викликач використає резервний список;
            // рівень Error, бо без модуля всі користувачі бачать однакові популярні ігри
            logger.LogError("Recommender request {Url} failed: {Message}", url, ex.Message);
            return null;
        }
    }

    public async Task<RecommenderStatusDto?> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(options.AdminTimeoutMs);
        try
        {
            var m = await httpClient.GetFromJsonAsync<ModelsResponse>("models", cts.Token);
            if (m == null) return null;
            return new RecommenderStatusDto
            {
                Source = m.Source,
                DefaultModel = m.Default,
                FittedAt = m.FittedAt,
                Refitting = m.Refitting,
                LastRefitError = m.LastRefitError,
                Items = m.Items,
                Users = m.Users,
                Interactions = m.Interactions,
                Models = m.Models.Select(x => x.Name).ToList()
            };
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException
                                       or System.Text.Json.JsonException)
        {
            logger.LogError("Recommender status request failed: {Message}", ex.Message);
            return null;
        }
    }

    public async Task<RecommenderRefitResultDto?> RefitAsync(CancellationToken cancellationToken = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(options.AdminTimeoutMs);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "refit");
            if (!string.IsNullOrEmpty(options.AdminToken))
                request.Headers.Add("X-Admin-Token", options.AdminToken);

            using var response = await httpClient.SendAsync(request, cts.Token);
            if (!response.IsSuccessStatusCode)
            {
                // 403 означає, що Recommender:AdminToken не збігається з REC_ADMIN_TOKEN модуля
                logger.LogError("Recommender refit rejected with status {Status}", (int)response.StatusCode);
                return null;
            }

            var r = await response.Content.ReadFromJsonAsync<RefitResponse>(cts.Token);
            return new RecommenderRefitResultDto { Started = r?.Started ?? false, Message = r?.Message ?? string.Empty };
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException
                                       or System.Text.Json.JsonException)
        {
            logger.LogError("Recommender refit request failed: {Message}", ex.Message);
            return null;
        }
    }

    private sealed class ModelsResponse
    {
        [JsonPropertyName("default")] public string? Default { get; set; }
        [JsonPropertyName("source")] public string Source { get; set; } = string.Empty;
        [JsonPropertyName("fitted_at")] public string? FittedAt { get; set; }
        [JsonPropertyName("refitting")] public bool Refitting { get; set; }
        [JsonPropertyName("last_refit_error")] public string? LastRefitError { get; set; }
        [JsonPropertyName("items")] public int Items { get; set; }
        [JsonPropertyName("users")] public int Users { get; set; }
        [JsonPropertyName("interactions")] public int Interactions { get; set; }
        [JsonPropertyName("models")] public List<ModelInfo> Models { get; set; } = [];
    }

    private sealed class ModelInfo
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    }

    private sealed class RefitResponse
    {
        [JsonPropertyName("started")] public bool Started { get; set; }
        [JsonPropertyName("message")] public string? Message { get; set; }
    }

    private sealed class RecommenderResponse
    {
        [JsonPropertyName("items")]
        public List<RecommenderItem> Items { get; set; } = [];
    }

    private sealed class RecommenderItem
    {
        [JsonPropertyName("item_id")]
        public System.Text.Json.JsonElement ItemId { get; set; }
    }
}
