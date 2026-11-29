using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class Mechanic
{
    public int Id { get; set; }
    public required string Name { get; set; }

    [JsonIgnore]
    public ICollection<MechanicGame> MechanicGames { get; set; } = [];
}
