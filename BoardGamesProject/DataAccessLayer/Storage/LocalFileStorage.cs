using Microsoft.AspNetCore.Http;

namespace DataAccessLayer.Storage;

/// <summary>
/// Stores files on the local disk. The original file extension is kept so that
/// static file middleware can serve the correct Content-Type.
/// </summary>
public class LocalFileStorage(FileStorageOptions options, string rootFullPath, IHttpContextAccessor httpContextAccessor) : IFileStorage
{
    public string RootFullPath { get; } = rootFullPath;

    public async Task SaveAsync(string key, IFormFile file)
    {
        await DeleteAsync(key);

        var extension = Path.GetExtension(file.FileName);
        var fullPath = ResolvePath(key) + extension.ToLowerInvariant();
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
        await file.CopyToAsync(stream);
    }

    public Task DeleteAsync(string key)
    {
        var existing = FindFile(key);
        if (existing != null) File.Delete(existing);
        return Task.CompletedTask;
    }

    public bool Exists(string key) => FindFile(key) != null;

    public string GetUrl(string key)
    {
        // зовнішні зображення (наприклад, імпортовані з BoardGameGeek) повертаються без змін
        if (key.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            key.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return key;

        var existing = FindFile(key);
        if (existing == null) return string.Empty;

        var relative = Path.GetRelativePath(RootFullPath, existing).Replace('\\', '/');
        var requestPath = "/" + options.RequestPath.Trim('/');

        var baseUrl = options.PublicBaseUrl;
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            var request = httpContextAccessor.HttpContext?.Request;
            baseUrl = request != null ? $"{request.Scheme}://{request.Host}" : string.Empty;
        }

        return $"{baseUrl!.TrimEnd('/')}{requestPath}/{Uri.EscapeDataString(relative).Replace("%2F", "/")}";
    }

    private string? FindFile(string key)
    {
        var basePath = ResolvePath(key);
        var directory = Path.GetDirectoryName(basePath)!;
        if (!Directory.Exists(directory)) return null;

        var name = Path.GetFileName(basePath);
        if (File.Exists(basePath)) return basePath;
        return Directory.EnumerateFiles(directory, name + ".*").FirstOrDefault();
    }

    private string ResolvePath(string key)
    {
        var fullPath = Path.GetFullPath(Path.Combine(RootFullPath, key.TrimStart('/', '\\')));
        var root = RootFullPath.EndsWith(Path.DirectorySeparatorChar) ? RootFullPath : RootFullPath + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Invalid storage key '{key}'");
        return fullPath;
    }
}
