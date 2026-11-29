using Serilog;
using Serilog.Events;

namespace BoardGamesProject.WebAPI.Extensions;

public static class LoggingExtensions
{
    public static void UseCustomSerilog(this ConfigureHostBuilder host)
    {
        host.UseSerilog((context, services, configuration) =>
        {
            configuration
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.File(
                    path: $"./Logs/log-{DateTime.UtcNow:yyyy-MM-dd}.txt",
                    rollingInterval: RollingInterval.Day,
                    restrictedToMinimumLevel: LogEventLevel.Error,
                    retainedFileCountLimit: 7,
                    fileSizeLimitBytes: 10 * 1024 * 1024,
                    shared: true,
                    flushToDiskInterval: TimeSpan.FromSeconds(1));
                //.WriteTo.Console();
        });
    }
}