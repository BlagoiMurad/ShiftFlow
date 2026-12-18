using ShiftFlow.Data.Enums;
using ShiftFlow.Services.Implementations;
using ShiftFlow.Services.Mapping;

namespace ShiftFlow.Tests;

/// <summary>Тестове на бизнес правилата за смените (Глава 2, правила 1–3).</summary>
public class ShiftServiceTests : IDisposable
{
    private readonly TestDb _t = new();
    private readonly ShiftService _service;
    private static readonly DateTime Day = DateTime.Today.AddDays(10);

    public ShiftServiceTests() => _service = new ShiftService(_t.Db, _t.Messages);

    public void Dispose() => _t.Dispose();

    [Fact]
    public async Task Create_ValidShift_IsSaved()
    {
        var result = await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(7), 8).ToDto());

        Assert.True(result.Succeeded);
        Assert.Single(_t.Db.Shifts);
    }

    [Fact]
    public async Task Create_EndBeforeStart_Fails()
    {
        var shift = _t.ShiftFor(_t.Ivan, Day.AddHours(15), 8);
        shift.End = shift.Start.AddHours(-1);

        var result = await _service.CreateAsync(shift.ToDto());

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Create_LongerThan12Hours_Fails()
    {
        var result = await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(6), 13).ToDto());

        Assert.False(result.Succeeded);
        Assert.Contains("12", result.Error);
    }

    [Fact]
    public async Task Create_NightShiftIntoNextDay_IsAllowed()
    {
        var result = await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(22), 8).ToDto());

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Create_OverlappingShift_Fails()
    {
        await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(7), 8).ToDto());

        var result = await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(12), 6).ToDto());

        Assert.False(result.Succeeded);
        Assert.Contains("вече има смяна", result.Error);
    }

    [Fact]
    public async Task Create_LessThan11HoursRest_Fails()
    {
        // 07:00–15:00, после 23:00 същия ден: само 8 часа почивка.
        await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(7), 8).ToDto());

        var result = await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(23), 6).ToDto());

        Assert.False(result.Succeeded);
        Assert.Contains("11 часа почивка", result.Error);
    }

    [Fact]
    public async Task Create_Exactly11HoursRest_IsAllowed()
    {
        // 07:00–15:00, после 02:00 на следващия ден: точно 11 часа почивка.
        await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(7), 8).ToDto());

        var result = await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddDays(1).AddHours(2), 6).ToDto());

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Create_SameTimeForDifferentEmployees_IsAllowed()
    {
        await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(7), 8).ToDto());

        var result = await _service.CreateAsync(_t.ShiftFor(_t.Maria, Day.AddHours(7), 8).ToDto());

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Create_DuringApprovedLeave_Fails()
    {
        _t.Db.LeaveRequests.Add(new()
        {
            EmployeeId = _t.Ivan.Id, Type = LeaveType.Paid, Status = RequestStatus.Approved,
            StartDate = Day, EndDate = Day.AddDays(2)
        });
        await _t.Db.SaveChangesAsync();

        var result = await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddDays(1).AddHours(7), 8).ToDto());

        Assert.False(result.Succeeded);
        Assert.Contains("отпуск", result.Error);
    }

    [Fact]
    public async Task Create_CancelledShiftDoesNotBlock()
    {
        var old = _t.ShiftFor(_t.Ivan, Day.AddHours(7), 8);
        old.Status = ShiftStatus.Cancelled;
        _t.Db.Shifts.Add(old);
        await _t.Db.SaveChangesAsync();

        var result = await _service.CreateAsync(_t.ShiftFor(_t.Ivan, Day.AddHours(7), 8).ToDto());

        Assert.True(result.Succeeded);
    }
}
