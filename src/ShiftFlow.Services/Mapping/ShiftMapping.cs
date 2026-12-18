using ShiftFlow.Data.Entities;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Mapping;

/// <summary>Преобразуване между Shift (Entity) и ShiftDto.</summary>
public static class ShiftMapping
{
    public static ShiftDto ToDto(this Shift s) => new()
    {
        Id = s.Id,
        EmployeeId = s.EmployeeId,
        EmployeeName = s.Employee?.FullName ?? string.Empty,
        DepartmentId = s.DepartmentId,
        DepartmentName = s.Department?.Name ?? string.Empty,
        Start = s.Start,
        End = s.End,
        BreakMinutes = s.BreakMinutes,
        Notes = s.Notes,
        Status = s.Status
    };

    public static Shift ToEntity(this ShiftDto d) => new()
    {
        Id = d.Id,
        EmployeeId = d.EmployeeId,
        DepartmentId = d.DepartmentId,
        Start = d.Start,
        End = d.End,
        BreakMinutes = d.BreakMinutes,
        Notes = d.Notes,
        Status = d.Status
    };
}
