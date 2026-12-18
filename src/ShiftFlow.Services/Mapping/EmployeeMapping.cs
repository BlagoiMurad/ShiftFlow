using ShiftFlow.Data.Entities;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Mapping;

/// <summary>Преобразуване между Employee (Entity) и EmployeeDto.</summary>
public static class EmployeeMapping
{
    public static EmployeeDto ToDto(this Employee e, string? role = null) => new()
    {
        Id = e.Id,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email ?? string.Empty,
        PhoneNumber = e.PhoneNumber,
        DepartmentId = e.DepartmentId,
        DepartmentName = e.Department?.Name,
        PositionId = e.PositionId,
        PositionName = e.Position?.Name,
        HireDate = e.HireDate,
        WeeklyHours = e.WeeklyHours,
        IsActive = e.IsActive,
        Role = role ?? string.Empty
    };

    /// <summary>Копира редактируемите полета от DTO в Entity.</summary>
    public static void CopyTo(this EmployeeDto dto, Employee e)
    {
        e.FirstName = dto.FirstName;
        e.LastName = dto.LastName;
        e.Email = dto.Email;
        e.UserName = dto.Email;
        e.PhoneNumber = dto.PhoneNumber;
        e.DepartmentId = dto.DepartmentId;
        e.PositionId = dto.PositionId;
        e.HireDate = dto.HireDate;
        e.WeeklyHours = dto.WeeklyHours;
    }
}
