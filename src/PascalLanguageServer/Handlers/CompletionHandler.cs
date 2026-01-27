using Microsoft.Extensions.Logging;

using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace PascalLanguageServer.Handlers;

public class CompletionHandler(ILogger<CompletionHandler> logger) : ICompletionHandler
{
    private readonly ILogger<CompletionHandler> _logger = logger;

    public CompletionRegistrationOptions GetRegistrationOptions(CompletionCapability capability, ClientCapabilities clientCapabilities)
    {
        return new CompletionRegistrationOptions
        {
            DocumentSelector = new TextDocumentSelector(new TextDocumentFilter { Pattern = "**/*.pas" }, new TextDocumentFilter { Pattern = "**/*.dpr" }),
            TriggerCharacters = new[] { ".", ":" }
        };
    }

    public Task<CompletionList> Handle(CompletionParams request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Completion requested at {Line}:{Character}",
                request.Position.Line,
                request.Position.Character);

        var completions = new CompletionList(isIncomplete: false, items: new[]
        {
            new CompletionItem
            {
                Label = "begin",
                Kind = CompletionItemKind.Keyword,
                Detail = "Pascal keyword"
            },
            new CompletionItem
            {
                Label = "MAX_VALUE",
                Kind = CompletionItemKind.Constant,
                Detail = "Constant"
            },
            new CompletionItem
            {
                Label = "MyProperty",
                Kind = CompletionItemKind.Property,
                Detail = "Sample property"
            }
        });

        return Task.FromResult(completions);
    }
}