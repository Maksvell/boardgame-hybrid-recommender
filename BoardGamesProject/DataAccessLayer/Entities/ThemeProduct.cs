using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class ThemeProduct
{
    public int Id { get; set; }
    public int ThemeId { get; set; }
    public int ProductId { get; set; }

    [JsonIgnore]
    public Product Product { get; set; } = null!;
    [JsonIgnore]
    public Theme Theme { get; set; } = null!;
}