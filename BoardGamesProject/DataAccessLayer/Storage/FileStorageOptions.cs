namespace DataAccessLayer.Storage;

public class FileStorageOptions
{
    /// <summary>Folder on disk where files are stored. Relative paths are resolved against the app content root.</summary>
    public string RootPath { get; set; } = "Uploads";

    /// <summary>URL path under which the stored files are served as static files.</summary>
    public string RequestPath { get; set; } = "/uploads";

    /// <summary>Optional absolute base URL (e.g. "https://localhost:7038"). If empty, the current request host is used.</summary>
    public string? PublicBaseUrl { get; set; }
}
