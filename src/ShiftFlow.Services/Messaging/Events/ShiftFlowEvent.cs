namespace ShiftFlow.Services.Messaging.Events;

/// <summary>
/// Общ клас за всички събития, които бизнес слоят изпраща към опашката (RabbitMQ).
/// RoutingKey определя вида на събитието, напр. "leave.submitted".
/// </summary>
public abstract record ShiftFlowEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredAt { get; init; } = DateTime.Now;

    /// <summary>Ключ, по който RabbitMQ насочва съобщението.</summary>
    public abstract string RoutingKey { get; }

    /// <summary>Кратък текст на български за известието.</summary>
    public abstract string Describe();
}
