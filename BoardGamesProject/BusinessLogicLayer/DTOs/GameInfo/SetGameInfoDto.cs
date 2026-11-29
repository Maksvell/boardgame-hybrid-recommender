namespace BusinessLogicLayer.DTOs.GameInfo;

public class SetGameInfoDto
{
    public int? MinAmountOfPlayers { get; set; }
    public int? MaxAmountOfPlayers { get; set; }
    public string? TimeOfGame { get; set; }
    public int? AgeLimit { get; set; }
    public string? Author { get; set; }
    public string? Composition { get; set; }
    public int? MinPlayTime { get; set; }
    public int? MaxPlayTime { get; set; }
    public float? Weight { get; set; }
    public int? YearPublished { get; set; }
    public List<int>? GenreIds { get; set; }
    public List<int>? CategoryIds { get; set; }
    public List<int>? MechanicIds { get; set; }
}