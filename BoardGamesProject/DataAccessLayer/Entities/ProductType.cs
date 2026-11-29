using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class ProductType
{
    public int Id { get; set; }
    public required  string Name { get; set; }

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = [];
}