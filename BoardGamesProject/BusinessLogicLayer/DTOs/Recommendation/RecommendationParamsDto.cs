namespace BusinessLogicLayer.DTOs.Recommendation;

public class RecommendationParamsDto
{
    public int Limit { get; set; } = 10;
    public int? Players { get; set; }
    public int? Age { get; set; }
    public string? Model { get; set; }
}
