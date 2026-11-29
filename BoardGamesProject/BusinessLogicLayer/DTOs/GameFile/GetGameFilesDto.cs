using System.Text.Json.Serialization;

namespace BusinessLogicLayer.DTOs.GameFile;

public class GetGameFilesDto
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string Url { get; set; }
}