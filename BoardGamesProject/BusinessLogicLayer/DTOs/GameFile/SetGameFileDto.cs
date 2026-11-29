using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.DTOs.GameFile;

public class SetGameFileDto
{
    public required string Name { get; set; }
    public IFormFile? File { get; set; }
}