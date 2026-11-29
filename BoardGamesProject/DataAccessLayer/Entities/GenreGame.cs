using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class GenreGame 
{
    public int Id { get; set; }
    public int GenreId { get; set; }
    public int GameInfoId { get; set; }

    [JsonIgnore]
    public GameInfo GameInfo { get; set; } = null!;
    [JsonIgnore]
    public Genre Genre { get; set; } = null!;
}