namespace BusinessLogicLayer.Services.RecommendationServices;

public class RecommenderOptions
{
    public const string SectionName = "Recommender";

    public string BaseUrl { get; set; } = "http://localhost:8001";
    public int TimeoutMs { get; set; } = 300;
    public string? DefaultModel { get; set; }

    /// <summary>Значення REC_ADMIN_TOKEN рекомендаційного модуля, якщо його задано.</summary>
    public string? AdminToken { get; set; }

    /// <summary>Час очікування для службових запитів (стан моделей, перерахунок).</summary>
    public int AdminTimeoutMs { get; set; } = 5000;
}
