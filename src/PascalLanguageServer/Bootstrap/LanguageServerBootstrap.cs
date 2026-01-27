using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using OmniSharp.Extensions.LanguageServer.Server;

using PascalLanguageServer.Handlers;

using Serilog;

namespace PascalLanguageServer.Bootstrap;

public static class LanguageServerBootstrap
{
    public static Task<LanguageServer> StartAsync(CancellationToken cancellationToken)
    {
        return LanguageServer.From(options => options
            .WithInput(Console.OpenStandardInput())
            .WithOutput(Console.OpenStandardOutput())
            .ConfigureLogging(logging => logging.ClearProviders().AddSerilog())
            .WithServices(services =>
            {
                services
                    .AddLogging()
                    .AddSingleton<CompletionHandler>()
                    .AddSingleton<HoverHandler>();
            })
            .OnInitialize((server, initializeParams, cancellationToken) =>
                {
                    var logger = server.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Bootstrap");

                    logger.LogInformation("Initialize request received.");
                    return Task.CompletedTask;
                })
            .OnInitialized((server, initializeParams, initializeResult, cancellationToken) =>
                {
                    var logger = server.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Bootstrap");

                    logger.LogInformation("Server initialized.");
                    return Task.CompletedTask;
                })
            , cancellationToken);
    }
}