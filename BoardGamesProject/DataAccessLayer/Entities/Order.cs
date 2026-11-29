using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;
public partial class Order {
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Status { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime EstimatedDeliveryDate { get; set; }
    public int PaymentType { get; set; }
    public int DeliveryType { get; set; }
    public required decimal Price { get; set; }

    [JsonIgnore]
    public virtual User User { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<ProductOrder> ProductOrders { get; set; } = [];

    public Order() { }
}
