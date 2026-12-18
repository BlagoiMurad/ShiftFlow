namespace ShiftFlow.Services.Messaging.Events;

/// <summary>Управител е одобрил или отказал размяна на смени.</summary>
public record SwapRequestReviewedEvent(int SwapRequestId, string RequesterId, string TargetEmployeeId, bool Approved)
    : ShiftFlowEvent
{
    public override string RoutingKey => Approved ? "swap.approved" : "swap.rejected";

    public override string Describe() => Approved
        ? $"Размяната №{SwapRequestId} е одобрена и смените са разменени."
        : $"Размяната №{SwapRequestId} е отказана.";
}
