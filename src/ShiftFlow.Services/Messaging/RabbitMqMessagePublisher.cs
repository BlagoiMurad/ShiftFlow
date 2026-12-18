using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using ShiftFlow.Services.Messaging.Events;

namespace ShiftFlow.Services.Messaging;

/// <summary>
/// Публикува събитията в RabbitMQ като JSON към exchange "shiftflow.events".
/// Ако брокерът не е достъпен, грешката се записва в лога, но не прекъсва работата на потребителя.
/// </summary>
public class RabbitMqMessagePublisher : IMessagePublisher
{
    private readonly RabbitMqConnection _connection;
    private readonly ILogger<RabbitMqMessagePublisher> _logger;

    public RabbitMqMessagePublisher(RabbitMqConnection connection, ILogger<RabbitMqMessagePublisher> logger)
    {
        _connection = connection;
        _logger = logger;
    }

    public async Task PublishAsync(ShiftFlowEvent message, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var channel = await _connection.CreateChannelAsync(cancellationToken);
            var properties = new BasicProperties
            {
                ContentType = "application/json",
                Persistent = true, // съобщението оцелява при рестарт на RabbitMQ
                MessageId = message.EventId.ToString(),
                Type = message.GetType().Name
            };
            await channel.BasicPublishAsync(_connection.Options.ExchangeName, message.RoutingKey,
                mandatory: false, basicProperties: properties, body: MessageSerializer.Serialize(message),
                cancellationToken: cancellationToken);

            _logger.LogInformation("Изпратено към RabbitMQ: {RoutingKey}", message.RoutingKey);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "RabbitMQ не е достъпен; събитието {RoutingKey} не е изпратено: {Text}",
                message.RoutingKey, message.Describe());
        }
    }
}
