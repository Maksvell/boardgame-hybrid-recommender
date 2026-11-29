using DataAccessLayer.Helpers;
using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class Product {
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Amount { get; set; }
    public string? Publisher { get; set; }
    public float Rating { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public int ProductTypeId { get; set; }
    public int? BggId { get; set; }

    public GameInfo? GameInfo { get; set; }
    [JsonIgnore]
    public ProductType ProductType { get; set; } = null!;
    [JsonIgnore]
    public ICollection<ThemeProduct> ThemeProducts { get; set; } = [];
    [JsonIgnore]
    public ICollection<ProductPhoto> ProductPhotos { get; set; } = [];
    [JsonIgnore]
    public ICollection<ProductOrder> ProductOrders { get; set; } = [];
    [JsonIgnore]
    public ICollection<History> Histories { get; set; } = [];
    [JsonIgnore]
    public ICollection<Review> Reviews { get; set; } = [];
    [JsonIgnore]
    public ICollection<ProductView> ProductViews { get; set; } = [];

    public override string ToString()
    {
        var baseInfo = $"Id: {Id}, " +
                       $"Name: {Name ?? Constants.NA_STRING}, " +
                       $"Description: {Description ?? Constants.NA_STRING}, " +
                       $"Price: {Price:C}, " +
                       $"Amount: {Amount}, " +
                       $"Publisher: {Publisher ?? Constants.NA_STRING}";

        if (GameInfo != null)
        {
            var gameInfoDetails = $" | Game Info: " +
                                  $"Author: {GameInfo.Author ?? Constants.NA_STRING}, " +
                                  $"Min Players: {GameInfo.MinAmountOfPlayers ?? 0}, " +
                                  $"Max Players: {GameInfo.MaxAmountOfPlayers ?? 0}, " +
                                  $"Time of Game: {GameInfo.TimeOfGame ?? Constants.NA_STRING}, " +
                                  $"Age Limit: {GameInfo.AgeLimit ?? 0}, " +
                                  $"Composition: {GameInfo.Composition ?? Constants.NA_STRING}";

            return baseInfo + gameInfoDetails;
        }

        return baseInfo;
    }

    public Product() { }
}
