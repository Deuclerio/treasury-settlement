using Microsoft.Extensions.Logging;
using TreasurySettlement.Application.Abstractions;

namespace TreasurySettlement.Infrastructure.Messaging;

public sealed class LoggingEventPublisher : IEventPublisher
{
    private readonly ILogger<LoggingEventPublisher> _logger;

    public LoggingEventPublisher(ILogger<LoggingEventPublisher> logger) => _logger = logger;

    public Task PublishAsync(string type, string payload, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Evento {Type} publicado em memória: {Payload}", type, payload);
        return Task.CompletedTask;
    }
}
