using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;
public class UserPhoto
{
    public int Id { get; set; }
    public string? Url { get; set; }
    public int UserId { get; set; }
    public bool IsMain { get; set; }

    [JsonIgnore]
    public User User { get; set; } = null!;
}
