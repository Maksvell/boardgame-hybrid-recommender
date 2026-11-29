using BusinessLogicLayer.DTOs.Recommendation;

namespace BusinessLogicLayer.Interfaces.IRecommendationServices;

/// <summary>
/// HTTP-клієнт рекомендаційного модуля (Python, FastAPI). Повертає ідентифікатори товарів
/// або null, якщо модуль недоступний чи не відповів за відведений час.
/// </summary>
public interface IRecommendationClient
{
    Task<IReadOnlyList<int>?> GetRecommendationsAsync(int userId, RecommendationParamsDto parameters,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<int>?> GetSimilarAsync(int productId, int limit, CancellationToken cancellationToken = default);

    /// <summary>Стан моделей модуля або null, якщо модуль недоступний.</summary>
    Task<RecommenderStatusDto?> GetStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>Запускає перерахунок моделей у модулі; null, якщо модуль недоступний або відмовив.</summary>
    Task<RecommenderRefitResultDto?> RefitAsync(CancellationToken cancellationToken = default);
}
