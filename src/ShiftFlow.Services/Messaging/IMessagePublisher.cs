using ShiftFlow.Services.Messaging.Events;

namespace ShiftFlow.Services.Messaging;

/// <summary>
/// Изпраща събития от бизнес слоя към опашката със съобщения.
/// Услугите зависят само от този интерфейс, а не от RabbitMQ директно.
/// </summary>
public interface IMessagePublisher
{
    /// <summary>
    /// Публикува събитие. Не хвърля изключение, ако брокерът не е достъпен:
    /// промяната в базата вече е записана и не бива да се губи заради известието.
    /// </summary>
    Task PublishAsync(ShiftFlowEvent message, CancellationToken cancellationToken = default);
}
