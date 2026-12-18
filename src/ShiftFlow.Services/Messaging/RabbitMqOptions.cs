namespace ShiftFlow.Services.Messaging;

/// <summary>Настройки за връзка с RabbitMQ (секция "RabbitMQ" в appsettings.json).</summary>
public class RabbitMqOptions
{
    public const string SectionName = "RabbitMQ";

    /// <summary>Ако е false, събитията само се записват в лога (приложението работи и без RabbitMQ).</summary>
    public bool Enabled { get; set; }

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";

    /// <summary>Exchange от тип topic, към който се публикуват всички събития.</summary>
    public string ExchangeName { get; set; } = "shiftflow.events";

    /// <summary>Опашка, от която чете NotificationConsumer.</summary>
    public string QueueName { get; set; } = "shiftflow.notifications";
}
