using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;
public class ProductPhoto {
	public int Id { get; set; }
	public string? Url { get; set; }
	public int ProductId { get; set; }
    public bool IsMain { get; set; }

    [JsonIgnore]
    public Product Product { get; set; } = null!;

    public ProductPhoto() { }
}