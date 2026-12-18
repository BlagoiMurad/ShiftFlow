namespace ShiftFlow.Services.Messaging.Events;

/// <summary>Управител е добавил нова смяна в графика на служител.</summary>
public record ShiftCreatedEvent(int ShiftId, string EmployeeId, DateTime Start, DateTime End) : ShiftFlowEvent
{
    public override string RoutingKey => "shift.created";

    public override string Describe() =>
        $"Нова смяна №{ShiftId}: {Start:dd.MM.yyyy HH:mm} – {End:HH:mm}.";
}
