using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class MechanicGame
{
    public int Id { get; set; }
    public int MechanicId { get; set; }
    public int GameInfoId { get; set; }

    [JsonIgnore]
    public GameInfo GameInfo { get; set; } = null!;
    [JsonIgnore]
    public Mechanic Mechanic { get; set; } = null!;
}
