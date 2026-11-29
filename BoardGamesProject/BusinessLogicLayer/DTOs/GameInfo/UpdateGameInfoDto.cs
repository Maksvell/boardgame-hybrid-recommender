using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.DTOs.GameInfo;

public class UpdateGameInfoDto
{
    public int? MinAmountOfPlayers { get; set; }
    public int? MaxAmountOfPlayers { get; set; }
    public string? TimeOfGame { get; set; }
    public int? AgeLimit { get; set; }
    public string? Author { get; set; }
    public string? Composition { get; set; }
    public int? MinPlayTime { get; set; }
    public int? MaxPlayTime { get; set; }
    public float? Weight { get; set; }
    public int? YearPublished { get; set; }

    public override string ToString()
    {
        return $"MinPlayers: {MinAmountOfPlayers ?? 0}, MaxPlayers: {MaxAmountOfPlayers ?? 0}, " +
               $"Time: {TimeOfGame ?? Constants.NA_STRING}, AgeLimit: {AgeLimit ?? 0}, Author: {Author ?? Constants.NA_STRING}, " +
               $"Composition: {Composition ?? Constants.NA_STRING}";
    }
}