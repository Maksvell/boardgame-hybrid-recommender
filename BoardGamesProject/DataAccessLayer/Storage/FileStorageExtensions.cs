using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;

namespace DataAccessLayer.Storage;

public static class FileStorageExtensions
{
    public static IServiceCollection AddLocalFileStorage(this IServiceCollection services, IConfiguration config, string contentRootPath)
    {
        var options = new FileStorageOptions();
        if (!string.IsNullOrWhiteSpace(config["FileStorage:RootPath"])) options.RootPath = config["FileStorage:RootPath"]!;
        if (!string.IsNullOrWhiteSpace(config["FileStorage:RequestPath"])) options.RequestPath = config["FileStorage:RequestPath"]!;
        options.PublicBaseUrl = config["FileStorage:PublicBaseUrl"];

        var rootFullPath = Path.GetFullPath(Path.IsPathRooted(options.RootPath)
            ? options.RootPath
            : Path.Combine(contentRootPath, options.RootPath));
        Directory.CreateDirectory(rootFullPath);

        services.AddHttpContextAccessor();
        services.AddSingleton(options);
        services.AddSingleton(sp => new LocalFileStorage(options, rootFullPath, sp.GetRequiredService<IHttpContextAccessor>()));
        services.AddSingleton<IFileStorage>(sp => sp.GetRequiredService<LocalFileStorage>());

        return services;
    }
}
