namespace ShiftFlow.Services.Messaging.Events;

/// <summary>Служител е предложил размяна на смяна на колега (колегата трябва да отговори).</summary>
public record SwapRequestSubmittedEvent(int SwapRequestId, int ShiftId, string RequesterId, string TargetEmployeeId)
    : ShiftFlowEvent
{
    public override string RoutingKey => "swap.submitted";

    public override string Describe() =>
        $"Нова заявка за размяна №{SwapRequestId} на смяна №{ShiftId}.";
}
