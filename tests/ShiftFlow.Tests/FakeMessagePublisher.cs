using ShiftFlow.Services.Messaging;
using ShiftFlow.Services.Messaging.Events;

namespace ShiftFlow.Tests;

/// <summary>Заместител на RabbitMQ в тестовете: само запомня изпратените събития.</summary>
public class FakeMessagePublisher : IMessagePublisher
{
    public List<ShiftFlowEvent> Published { get; } = new();

    public Task PublishAsync(ShiftFlowEvent message, CancellationToken cancellationToken = default)
    {
        Published.Add(message);
        return Task.CompletedTask;
    }
}
