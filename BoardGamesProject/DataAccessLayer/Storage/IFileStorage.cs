using Microsoft.AspNetCore.Http;

namespace DataAccessLayer.Storage;

/// <summary>
/// Abstraction over the file storage used for product/user/review photos and game files.
/// Keys look like "product-photo/12-34" (folder/name without extension).
/// </summary>
public interface IFileStorage
{
    Task SaveAsync(string key, IFormFile file);
    Task DeleteAsync(string key);
    bool Exists(string key);
    /// <summary>Returns a public URL for the stored object (empty string if it does not exist).</summary>
    string GetUrl(string key);
}
