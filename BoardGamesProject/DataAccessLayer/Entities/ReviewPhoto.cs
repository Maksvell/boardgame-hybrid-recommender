using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class ReviewPhoto
{
    public int Id { get; set; }
    public string? Url { get; set; }
    public int ReviewId { get; set; }

    [JsonIgnore]
    public virtual Review Review { get; set; } = null!;
}