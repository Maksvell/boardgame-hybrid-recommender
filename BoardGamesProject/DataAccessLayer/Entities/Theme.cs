using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class Theme
{
    public int Id { get; set; }
    public required string Name { get; set; }

    [JsonIgnore]
    public ICollection<ThemeProduct> ThemeProducts { get; set; } = [];
}