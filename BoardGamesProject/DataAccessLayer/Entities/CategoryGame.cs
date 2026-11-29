using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class CategoryGame
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public int GameInfoId { get; set; }

    [JsonIgnore]
    public GameInfo GameInfo { get; set; } = null!;
    [JsonIgnore]
    public Category Category { get; set; } = null!;
}