using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public partial class Genre 
{
    public int Id { get; set; }
    public required string Name { get; set; }

    [JsonIgnore]
    public ICollection<GenreGame> GenreGames { get; set; } = [];
}
