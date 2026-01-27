using Serilog;

namespace PascalLanguageServer.Infrastructure.Logging;

internal static class LoggingConfigurator
{
    internal static void Configure()
    {
        Directory.CreateDirectory("logs");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(
                    path: "logs/pascal-language-server.log",
                    rollingInterval: RollingInterval.Day
                    )
            .CreateLogger();
    }
}