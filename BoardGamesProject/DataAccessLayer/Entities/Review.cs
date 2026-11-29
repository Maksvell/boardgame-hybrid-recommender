using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class Review
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public string? Text { get; set; }
    public int Rating { get; set; }
    public DateTime Date { get; set; }
    public int NumOfPositiveReactions { get; set; } = 0;
    public int NumOfNegativeReactions { get; set; } = 0;

    public User User { get; set; } = null!;
    [JsonIgnore]
    public Product Product { get; set; } = null!;
    public List<Reaction> Reactions { get; set; } = [];
    public List<ReviewPhoto> ReviewPhotos { get; set; } = [];
}