using PascalLanguageServer.Bootstrap;
using PascalLanguageServer.Infrastructure.Logging;

using Serilog;

namespace PascalLanguageServer;

public class Program
{
    public static async Task Main(string[] args)
    {
        LoggingConfigurator.Configure();

        Log.Information("Process started. Args: {Args}", string.Join(' ', args));

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            Log.Fatal(e.ExceptionObject as Exception, "Unhandled exception.");
        };
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Log.Fatal(e.Exception, "Unobserved task exception.");
            e.SetObserved();
        };

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            Log.Information("Cancellation requested via Ctrl+C.");
            cts.Cancel();
        };

        try
        {
            var server = await LanguageServerBootstrap.StartAsync(cts.Token);
            await server.WaitForExit;

            Log.Information("Language server exited normally.");
        }
        catch (OperationCanceledException)
        {
            Log.Information("Language Server shutdown via cancellation.");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Fatal Error in Pascal Language Server");
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}