using System.Text;
using ShiftFlow.Data.Enums;
using ShiftFlow.Services.DTOs;
using ShiftFlow.Services.Implementations;
using ShiftFlow.Services.Mapping;
using ShiftFlow.Services.Messaging;
using ShiftFlow.Services.Messaging.Events;

namespace ShiftFlow.Tests;

/// <summary>Тестове на събитията, които услугите изпращат към опашката (RabbitMQ).</summary>
public class MessagingTests : IDisposable
{
    private readonly TestDb _t = new();
    private static readonly DateTime March = new(DateTime.Today.Year + 1, 3, 2);

    public void Dispose() => _t.Dispose();

    private LeaveRequestDto Paid(DateTime start, int days) => new()
    {
        EmployeeId = _t.Ivan.Id, Type = LeaveType.Paid, StartDate = start, EndDate = start.AddDays(days - 1)
    };

    [Fact]
    public async Task LeaveCreate_PublishesSubmittedEvent()
    {
        var service = new LeaveService(_t.Db, _t.Messages);
        var request = Paid(March, 3);

        await service.CreateAsync(request);

        var message = Assert.IsType<LeaveRequestSubmittedEvent>(Assert.Single(_t.Messages.Published));
        Assert.Equal(request.Id, message.LeaveRequestId);
        Assert.Equal("leave.submitted", message.RoutingKey);
    }

    [Fact]
    public async Task LeaveCreate_Invalid_PublishesNothing()
    {
        var service = new LeaveService(_t.Db, _t.Messages);

        var result = await service.CreateAsync(Paid(March, 25)); // над 20 дни

        Assert.False(result.Succeeded);
        Assert.Empty(_t.Messages.Published);
    }

    [Fact]
    public async Task LeaveApprove_PublishesApprovedEventWithCancelledShifts()
    {
        var service = new LeaveService(_t.Db, _t.Messages);
        _t.Db.Shifts.Add(_t.ShiftFor(_t.Ivan, March.AddHours(8), 8));
        await _t.Db.SaveChangesAsync();
        var request = Paid(March, 2);
        await service.CreateAsync(request);

        await service.ReviewAsync(request.Id, _t.Maria.Id, approve: true, comment: null);

        var message = Assert.IsType<LeaveRequestReviewedEvent>(_t.Messages.Published.Last());
        Assert.True(message.Approved);
        Assert.Equal(1, message.CancelledShifts);
        Assert.Equal("leave.approved", message.RoutingKey);
    }

    [Fact]
    public async Task ShiftCreate_PublishesShiftCreatedEvent()
    {
        var service = new ShiftService(_t.Db, _t.Messages);

        await service.CreateAsync(_t.ShiftFor(_t.Ivan, March.AddHours(7), 8).ToDto());

        var message = Assert.IsType<ShiftCreatedEvent>(Assert.Single(_t.Messages.Published));
        Assert.Equal(_t.Ivan.Id, message.EmployeeId);
    }

    [Fact]
    public void Serializer_RoundTrip_KeepsData()
    {
        var original = new SwapRequestReviewedEvent(7, "a", "b", Approved: false);

        var body = MessageSerializer.Serialize(original);
        var copy = MessageSerializer.Deserialize(nameof(SwapRequestReviewedEvent), body);

        Assert.Equal(original, copy);
        Assert.Equal("swap.rejected", copy!.RoutingKey);
    }

    [Fact]
    public void Serializer_UnknownType_ReturnsNull()
    {
        Assert.Null(MessageSerializer.Deserialize("Unknown", Encoding.UTF8.GetBytes("{}")));
    }
}
