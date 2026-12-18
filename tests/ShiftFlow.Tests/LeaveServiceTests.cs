using ShiftFlow.Services.DTOs;
using ShiftFlow.Data.Enums;
using ShiftFlow.Services.Implementations;

namespace ShiftFlow.Tests;

/// <summary>Тестове на правилата за отпуск (Глава 2, правила 3 и 4).</summary>
public class LeaveServiceTests : IDisposable
{
    private readonly TestDb _t = new();
    private readonly LeaveService _service;
    // Дата в следващата година, за да не зависят тестовете от днешната дата.
    private static readonly DateTime March = new(DateTime.Today.Year + 1, 3, 2);

    public LeaveServiceTests() => _service = new LeaveService(_t.Db, _t.Messages);

    public void Dispose() => _t.Dispose();

    private LeaveRequestDto Paid(DateTime start, int days) => new()
    {
        EmployeeId = _t.Ivan.Id, Type = LeaveType.Paid, StartDate = start, EndDate = start.AddDays(days - 1)
    };

    [Fact]
    public async Task Create_ValidRequest_WaitsForManager()
    {
        var request = Paid(March, 5);

        var result = await _service.CreateAsync(request);

        Assert.True(result.Succeeded);
        Assert.Equal(RequestStatus.PendingManager, request.Status);
    }

    [Fact]
    public async Task Create_EndBeforeStart_Fails()
    {
        var request = Paid(March, 1);
        request.EndDate = March.AddDays(-2);

        var result = await _service.CreateAsync(request);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Create_PaidLeaveInThePast_Fails()
    {
        var result = await _service.CreateAsync(Paid(DateTime.Today.AddDays(-3), 1));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Create_OverlappingRequest_Fails()
    {
        await _service.CreateAsync(Paid(March, 5));

        var result = await _service.CreateAsync(Paid(March.AddDays(3), 2));

        Assert.False(result.Succeeded);
        Assert.Contains("застъпва", result.Error);
    }

    [Fact]
    public async Task Create_MoreThan20PaidDays_Fails()
    {
        await _service.CreateAsync(Paid(March, 15));

        // 15 чакащи + 6 нови = 21 > 20: чакащите заявки също се броят.
        var result = await _service.CreateAsync(Paid(March.AddMonths(2), 6));

        Assert.False(result.Succeeded);
        Assert.Contains("5 дни", result.Error);
    }

    [Fact]
    public async Task Create_Exactly20PaidDays_IsAllowed()
    {
        await _service.CreateAsync(Paid(March, 15));

        var result = await _service.CreateAsync(Paid(March.AddMonths(2), 5));

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Approve_CancelsShiftsDuringLeave()
    {
        var shift = _t.ShiftFor(_t.Ivan, March.AddDays(1).AddHours(7), 8);
        _t.Db.Shifts.Add(shift);
        var request = Paid(March, 3);
        await _service.CreateAsync(request);

        var result = await _service.ReviewAsync(request.Id, _t.Maria.Id, approve: true, comment: null);

        Assert.True(result.Succeeded);
        Assert.Equal(RequestStatus.Approved, _t.Db.LeaveRequests.Single().Status);
        Assert.Equal(ShiftStatus.Cancelled, shift.Status);
    }

    [Fact]
    public async Task Review_AlreadyProcessed_Fails()
    {
        var request = Paid(March, 2);
        await _service.CreateAsync(request);
        await _service.ReviewAsync(request.Id, _t.Maria.Id, approve: false, comment: "Няма заместник");

        var result = await _service.ReviewAsync(request.Id, _t.Maria.Id, approve: true, comment: null);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Cancel_ByAnotherEmployee_Fails()
    {
        var request = Paid(March, 2);
        await _service.CreateAsync(request);

        var result = await _service.CancelAsync(request.Id, _t.Maria.Id);

        Assert.False(result.Succeeded);
    }
}
