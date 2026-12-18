using ShiftFlow.Data.Entities;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Mapping;

/// <summary>Преобразуване между Entity (слой за данни) и DTO (бизнес слой) за отдели и длъжности.</summary>
public static class DepartmentMapping
{
    public static DepartmentDto ToDto(this Department d) => new()
    {
        Id = d.Id,
        Name = d.Name,
        Description = d.Description,
        MinStaffPerShift = d.MinStaffPerShift,
        EmployeeCount = d.Employees.Count
    };

    public static PositionDto ToDto(this Position p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        HourlyRate = p.HourlyRate,
        EmployeeCount = p.Employees.Count
    };
}
