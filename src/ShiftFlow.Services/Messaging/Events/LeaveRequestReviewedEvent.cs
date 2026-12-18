namespace ShiftFlow.Services.Messaging.Events;

/// <summary>Управител е одобрил или отказал заявка за отпуск (служителят трябва да бъде уведомен).</summary>
public record LeaveRequestReviewedEvent(int LeaveRequestId, string EmployeeId, bool Approved, int CancelledShifts)
    : ShiftFlowEvent
{
    public override string RoutingKey => Approved ? "leave.approved" : "leave.rejected";

    public override string Describe() => Approved
        ? $"Заявката за отпуск №{LeaveRequestId} е одобрена. Отменени смени: {CancelledShifts}."
        : $"Заявката за отпуск №{LeaveRequestId} е отказана.";
}
