using BusinessLogicLayer.DTOs.GameFile;

namespace BusinessLogicLayer.DTOs.GameInfo;

public class GetGameInfoDto
{
    public int Id { get; set; }
    public string? AmountOfPlayers { get; set; }
    public string? TimeOfGame { get; set; }
    public string? AgeLimit { get; set; }
    public string? Author { get; set; }
    public string? Composition { get; set; }
    public int? MinPlayTime { get; set; }
    public int? MaxPlayTime { get; set; }
    public float? Weight { get; set; }
    public int? YearPublished { get; set; }
    public List<GetGameFilesDto>? GameFiles { get; set; }
    public List<string>? Genres { get; set; }
    public List<string>? Categories { get; set; }
    public List<string>? Mechanics { get; set; }
}