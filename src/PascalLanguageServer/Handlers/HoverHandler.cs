using Microsoft.Extensions.Logging;

using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace PascalLanguageServer.Handlers;

public class HoverHandler(ILogger<HoverHandler> logger) : IHoverHandler
{
    private readonly ILogger<HoverHandler> _logger = logger;

    public Task<Hover?> Handle(HoverParams request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Hover requested at {Line}:{Character}",
                request.Position.Line,
                request.Position.Character);

        return Task.FromResult<Hover?>(new Hover
        {
            Contents = new MarkedStringsOrMarkupContent(
                        new MarkupContent
                        {
                            Kind = MarkupKind.Markdown,
                            Value = $"**Pascal Language Server**\n\nYou hovered at line {request.Position.Line}, character {request.Position.Character}."
                        }
                        )
        });
    }

    public HoverRegistrationOptions GetRegistrationOptions(HoverCapability capability, ClientCapabilities clientCapabilities)
    {
        return new HoverRegistrationOptions
        {
            DocumentSelector = new TextDocumentSelector([new TextDocumentFilter { Pattern = "**/*.pas" }, new TextDocumentFilter { Pattern = "**/*.dpr" }])
        };
    }

}