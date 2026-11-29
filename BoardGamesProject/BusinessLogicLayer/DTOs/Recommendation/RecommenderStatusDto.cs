namespace BusinessLogicLayer.DTOs.Recommendation;

/// <summary>Стан рекомендаційного модуля для адміністративної панелі.</summary>
public class RecommenderStatusDto
{
    public string Source { get; set; } = string.Empty;
    public string? DefaultModel { get; set; }
    public string? FittedAt { get; set; }
    public bool Refitting { get; set; }
    public string? LastRefitError { get; set; }
    public int Items { get; set; }
    public int Users { get; set; }
    public int Interactions { get; set; }
    public List<string> Models { get; set; } = [];
}
