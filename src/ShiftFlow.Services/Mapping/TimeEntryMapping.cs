using ShiftFlow.Data.Entities;
using ShiftFlow.Services.DTOs;
using ShiftFlow.Services.Implementations;

namespace ShiftFlow.Services.Mapping;

/// <summary>Преобразуване между TimeEntry (Entity) и TimeEntryDto.</summary>
public static class TimeEntryMapping
{
    public static TimeEntryDto ToDto(this TimeEntry t) => new()
    {
        Id = t.Id,
        EmployeeId = t.EmployeeId,
        EmployeeName = t.Employee?.FullName ?? string.Empty,
        DepartmentName = t.Employee?.Department?.Name,
        ShiftId = t.ShiftId,
        ShiftStart = t.Shift?.Start,
        ShiftEnd = t.Shift?.End,
        ClockIn = t.ClockIn,
        ClockOut = t.ClockOut,
        Note = t.Note,
        IsManualCorrection = t.IsManualCorrection,
        IsLate = t.Shift != null && t.ClockIn > t.Shift.Start.AddMinutes(ReportService.LateToleranceMinutes)
    };

    public static TimeEntry ToEntity(this TimeEntryDto d) => new()
    {
        Id = d.Id,
        EmployeeId = d.EmployeeId,
        ShiftId = d.ShiftId,
        ClockIn = d.ClockIn,
        ClockOut = d.ClockOut,
        Note = d.Note,
        IsManualCorrection = d.IsManualCorrection
    };
}
