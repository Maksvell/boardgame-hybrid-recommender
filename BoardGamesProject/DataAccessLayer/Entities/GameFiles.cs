using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class GameFiles
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Url { get; set; }
    public int GameInfoId { get; set; }

    [JsonIgnore]
    public GameInfo GameInfo { get; set; } = null!;
}