namespace BusinessLogicLayer.DTOs.Recommendation;

public class RecommenderRefitResultDto
{
    /// <summary>false, якщо перерахунок уже виконується.</summary>
    public bool Started { get; set; }
    public string Message { get; set; } = string.Empty;
}
