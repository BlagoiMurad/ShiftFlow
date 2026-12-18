using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ShiftFlow.Services.Messaging;

/// <summary>
/// Фонова услуга, която чете опашката "shiftflow.notifications" и обработва известията.
/// Засега известието се записва в лога; тук може да се добави изпращане на имейл.
/// Ако RabbitMQ не е пуснат, опитва да се свърже отново на всеки 30 секунди.
/// </summary>
public class NotificationConsumer : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(30);

    private readonly RabbitMqConnection _connection;
    private readonly ILogger<NotificationConsumer> _logger;

    public NotificationConsumer(RabbitMqConnection connection, ILogger<NotificationConsumer> logger)
    {
        _connection = connection;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var channel = await _connection.CreateChannelAsync(stoppingToken);
                await channel.BasicQosAsync(0, prefetchCount: 10, global: false, cancellationToken: stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += async (_, args) =>
                {
                    var message = MessageSerializer.Deserialize(args.BasicProperties.Type ?? "", args.Body.Span);
                    if (message == null)
                        _logger.LogWarning("Непознато съобщение с ключ {RoutingKey} се пропуска", args.RoutingKey);
                    else
                        _logger.LogInformation("Известие [{RoutingKey}]: {Text}", args.RoutingKey, message.Describe());

                    // Потвърждаваме, за да бъде махнато съобщението от опашката.
                    await channel.BasicAckAsync(args.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
                };

                await channel.BasicConsumeAsync(_connection.Options.QueueName, autoAck: false, consumer,
                    stoppingToken);
                _logger.LogInformation("Слушам опашката {Queue}", _connection.Options.QueueName);

                // Чакаме, докато приложението спре или връзката падне.
                while (!stoppingToken.IsCancellationRequested && channel.IsOpen)
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Няма връзка с RabbitMQ ({Error}). Нов опит след {Seconds} s.",
                    ex.Message, RetryDelay.TotalSeconds);
            }

            try { await Task.Delay(RetryDelay, stoppingToken); }
            catch (OperationCanceledException) { break; }
        }
    }
}
