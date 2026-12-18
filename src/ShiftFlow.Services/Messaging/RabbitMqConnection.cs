using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace ShiftFlow.Services.Messaging;

/// <summary>
/// Една обща връзка към RabbitMQ за цялото приложение (singleton).
/// Създава се при първата нужда; ако брокерът падне, при следващото съобщение се свързва отново.
/// Тук се обявяват и exchange-ът, опашката и връзката между тях.
/// </summary>
public sealed class RabbitMqConnection : IAsyncDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqConnection> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private IConnection? _connection;

    public RabbitMqConnection(IOptions<RabbitMqOptions> options, ILogger<RabbitMqConnection> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public RabbitMqOptions Options => _options;

    /// <summary>Отваря нов канал. Exchange-ът и опашката се създават, ако ги няма.</summary>
    public async Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default)
    {
        var connection = await GetConnectionAsync(cancellationToken);
        var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(_options.ExchangeName, ExchangeType.Topic, durable: true,
            autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(_options.QueueName, durable: true, exclusive: false,
            autoDelete: false, cancellationToken: cancellationToken);
        // "#" = всички ключове: опашката за известия получава всяко събитие.
        await channel.QueueBindAsync(_options.QueueName, _options.ExchangeName, "#",
            cancellationToken: cancellationToken);

        return channel;
    }

    private async Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        if (_connection is { IsOpen: true }) return _connection;

        await _lock.WaitAsync(cancellationToken);
        try
        {
            if (_connection is { IsOpen: true }) return _connection;
            if (_connection != null) await _connection.DisposeAsync();

            var factory = new ConnectionFactory
            {
                HostName = _options.HostName,
                Port = _options.Port,
                UserName = _options.UserName,
                Password = _options.Password,
                VirtualHost = _options.VirtualHost,
                ClientProvidedName = "ShiftFlow"
            };
            _connection = await factory.CreateConnectionAsync(cancellationToken);
            _logger.LogInformation("Свързан с RabbitMQ на {Host}:{Port}", _options.HostName, _options.Port);
            return _connection;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection != null) await _connection.DisposeAsync();
        _lock.Dispose();
    }
}
