using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class GameInfo
{
    public int Id { get; set; }
    public int ProductId { get; set; }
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

    [JsonIgnore]
    public ICollection<GameFiles> GameFiles { get; set; } = [];
    [JsonIgnore]
    public Product Product { get; set; } = null!;
    [JsonIgnore]
    public ICollection<GenreGame> GenreGames { get; set; } = [];
    [JsonIgnore]
    public ICollection<CategoryGame> CategoryGames { get; set; } = [];
    [JsonIgnore]
    public ICollection<MechanicGame> MechanicGames { get; set; } = [];
}
