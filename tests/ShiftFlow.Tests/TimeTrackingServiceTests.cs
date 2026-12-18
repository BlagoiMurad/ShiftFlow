using ShiftFlow.Services.DTOs;
using ShiftFlow.Data.Enums;
using ShiftFlow.Services.Implementations;

namespace ShiftFlow.Tests;

/// <summary>Тестове на отчитането на работното време (Глава 2, правила 6 и 7).</summary>
public class TimeTrackingServiceTests : IDisposable
{
    private readonly TestDb _t = new();
    private readonly TimeTrackingService _service;
    private static readonly DateTime Day = DateTime.Today.AddDays(5);

    public TimeTrackingServiceTests() => _service = new TimeTrackingService(_t.Db);

    public void Dispose() => _t.Dispose();

    [Fact]
    public async Task ClockIn_LinksEntryToTodaysShift()
    {
        var shift = _t.ShiftFor(_t.Ivan, Day.AddHours(7), 8);
        _t.Db.Shifts.Add(shift);
        await _t.Db.SaveChangesAsync();

        var result = await _service.ClockInAsync(_t.Ivan.Id, Day.AddHours(6).AddMinutes(50));

        Assert.True(result.Succeeded);
        Assert.Equal(shift.Id, result.Value!.ShiftId);
    }

    [Fact]
    public async Task ClockIn_Twice_Fails()
    {
        await _service.ClockInAsync(_t.Ivan.Id, Day.AddHours(7));

        var result = await _service.ClockInAsync(_t.Ivan.Id, Day.AddHours(8));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task ClockOut_WithoutClockIn_Fails()
    {
        var result = await _service.ClockOutAsync(_t.Ivan.Id, null, Day.AddHours(15));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task ClockOut_AtEndOfShift_CompletesShift()
    {
        var shift = _t.ShiftFor(_t.Ivan, Day.AddHours(7), 8);
        _t.Db.Shifts.Add(shift);
        await _t.Db.SaveChangesAsync();
        await _service.ClockInAsync(_t.Ivan.Id, Day.AddHours(7));

        var result = await _service.ClockOutAsync(_t.Ivan.Id, "Край", Day.AddHours(15));

        Assert.True(result.Succeeded);
        Assert.Equal(8, result.Value!.WorkedHours, precision: 2);
        Assert.Equal(ShiftStatus.Completed, shift.Status);
    }

    [Fact]
    public async Task Correction_ClockOutBeforeClockIn_Fails()
    {
        var entry = new TimeEntryDto { EmployeeId = _t.Ivan.Id, ClockIn = Day.AddHours(15), ClockOut = Day.AddHours(7), Note = "Грешка" };

        var result = await _service.SaveCorrectionAsync(entry);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Correction_LongerThan24Hours_Fails()
    {
        var entry = new TimeEntryDto { EmployeeId = _t.Ivan.Id, ClockIn = Day, ClockOut = Day.AddHours(25), Note = "Грешка" };

        var result = await _service.SaveCorrectionAsync(entry);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Correction_OverlappingEntry_Fails()
    {
        await _service.SaveCorrectionAsync(new TimeEntryDto { EmployeeId = _t.Ivan.Id, ClockIn = Day.AddHours(7), ClockOut = Day.AddHours(15), Note = "Забравен вход" });

        var result = await _service.SaveCorrectionAsync(new TimeEntryDto { EmployeeId = _t.Ivan.Id, ClockIn = Day.AddHours(14), ClockOut = Day.AddHours(18), Note = "Друг" });

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Correction_IsMarkedAsManual()
    {
        var entry = new TimeEntryDto { EmployeeId = _t.Ivan.Id, ClockIn = Day.AddHours(7), ClockOut = Day.AddHours(15), Note = "Забравен вход" };

        var result = await _service.SaveCorrectionAsync(entry);

        Assert.True(result.Succeeded);
        Assert.True(_t.Db.TimeEntries.Single().IsManualCorrection);
    }
}
