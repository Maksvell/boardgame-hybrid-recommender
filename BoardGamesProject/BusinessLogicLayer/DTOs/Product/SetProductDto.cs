using BusinessLogicLayer.DTOs.GameInfo;
using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.DTOs.Product;

public class SetProductDto
{
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public required int Amount { get; set; }
    public string? Description { get; set; }
    public string? Publisher { get; set; }
    public int ProductTypeId { get; set; }
    public List<int>? ThemeIds { get; set; }
    public SetGameInfoDto? GameInfo { get; set; }

    public override string ToString()
    {
        var themes = ThemeIds != null && ThemeIds.Count != 0
            ? string.Join(", ", ThemeIds)
            : Constants.NONE_STRING;

        var baseInfo = $"Name: {Name}, " +
                       $"Price: {Price}, " +
                       $"Amount: {Amount}, " +
                       $"Description: {Description ?? Constants.NA_STRING}, " +
                       $"Publisher: {Publisher ?? Constants.NA_STRING}, " +
                       $"Themes: {themes}";

        if (GameInfo != null)
        {
            var genres = GameInfo.GenreIds != null && GameInfo.GenreIds.Count != 0
                ? string.Join(", ", GameInfo.GenreIds)
                : Constants.NONE_STRING;

            var categories = GameInfo.CategoryIds != null && GameInfo.CategoryIds.Count != 0
                ? string.Join(", ", GameInfo.CategoryIds)
                : Constants.NONE_STRING;

            var gameInfoDetails = $" | Game Info: " +
                                  $"Author: {GameInfo.Author ?? Constants.NA_STRING}, " +
                                  $"Min Players: {GameInfo.MinAmountOfPlayers ?? 0}, " +
                                  $"Max Players: {GameInfo.MaxAmountOfPlayers ?? 0}, " +
                                  $"Time of Game: {GameInfo.TimeOfGame ?? Constants.NA_STRING}, " +
                                  $"Age Limit: {GameInfo.AgeLimit ?? 0}, " +
                                  $"Composition: {GameInfo.Composition ?? Constants.NA_STRING}, " +
                                  $"Genres: {genres}, " +
                                  $"Categories: {categories}";

            return baseInfo + gameInfoDetails;
        }

        return baseInfo;
    }
}