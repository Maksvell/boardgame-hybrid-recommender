using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.DTOs.Product;

public class ProductParamsDto : PaginationParams
{
    public decimal MinPrice { get; set; } = Constants.BASE_MIN_PRICE;
    public decimal MaxPrice { get; set; } = Constants.BASE_MAX_PRICE;
    public int MinAmountOfPlayers { get; set; } = Constants.BASE_MIN_AMOUNT_OF_PLAYERS;
    public int MaxAmountOfPlayers { get; set; } = Constants.BASE_MAX_AMOUNT_OF_PLAYERS;
    public int MinAge { get; set; } = Constants.BASE_MIN_AGE;
    public int MaxAge { get; set; } = Constants.BASE_MAX_AGE;
    public string? OrderBy { get; set; }
    public bool InStock { get; set; } = true;
    public string? Search {  get; set; }
    public List<string>? TypeNames { get; set; }
    public List<string>? ThemeNames { get; set; }
    public List<string>? GenreNames { get; set; }
    public List<string>? CategoryNames { get; set; }
    public List<string>? MechanicNames { get; set; }
}