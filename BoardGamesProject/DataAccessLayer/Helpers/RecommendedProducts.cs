namespace DataAccessLayer.Helpers;

public class RecommendedProducts
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public float Rating { get; set; }
    public int AmountOfReviews { get; set; }
    // Nullable: non-game products (accessories) have no GameInfo
    public int? MinAmountOfPlayers { get; set; }
    public int? MaxAmountOfPlayers { get; set; }
    public int? AgeLimit { get; set; }
    public string? MainPhoto { get; set; }
}
