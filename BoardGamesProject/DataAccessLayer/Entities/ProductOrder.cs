using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public partial class ProductOrder {
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Count { get; set; }
    public decimal Price { get; set; }

    [JsonIgnore]
    public virtual Product Product { get; set; } = null!;
    [JsonIgnore]
    public virtual Order Order { get; set; } = null!;

    public ProductOrder() { }
}