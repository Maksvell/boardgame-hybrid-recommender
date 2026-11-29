using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

/// <summary>
/// Перегляд сторінки товару користувачем. Неявний відгук для рекомендаційної системи,
/// окремий від History (журналу змін товарів для адміністратора).
/// </summary>
public class ProductView
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public DateTime ViewedAt { get; set; }

    [JsonIgnore]
    public User User { get; set; } = null!;
    [JsonIgnore]
    public Product Product { get; set; } = null!;
}
