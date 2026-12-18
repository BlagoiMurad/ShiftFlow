namespace ShiftFlow.Services.Messaging.Events;

/// <summary>Служител е подал заявка за отпуск (управителят трябва да я прегледа).</summary>
public record LeaveRequestSubmittedEvent(int LeaveRequestId, string EmployeeId, DateTime StartDate, DateTime EndDate)
    : ShiftFlowEvent
{
    public override string RoutingKey => "leave.submitted";

    public override string Describe() =>
        $"Нова заявка за отпуск №{LeaveRequestId} за периода {StartDate:dd.MM.yyyy} – {EndDate:dd.MM.yyyy}.";
}
