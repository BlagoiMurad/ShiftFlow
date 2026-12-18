using Microsoft.Extensions.Logging;
using ShiftFlow.Services.Messaging.Events;

namespace ShiftFlow.Services.Messaging;

/// <summary>
/// Използва се, когато RabbitMQ е изключен в настройките: събитията само се записват в лога.
/// Така приложението може да се пусне и без брокер (напр. на училищен компютър).
/// </summary>
public class LoggingMessagePublisher : IMessagePublisher
{
    private readonly ILogger<LoggingMessagePublisher> _logger;

    public LoggingMessagePublisher(ILogger<LoggingMessagePublisher> logger) => _logger = logger;

    public Task PublishAsync(ShiftFlowEvent message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Събитие {RoutingKey} (без RabbitMQ): {Text}", message.RoutingKey, message.Describe());
        return Task.CompletedTask;
    }
}
