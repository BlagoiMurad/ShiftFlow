using ShiftFlow.Data.Entities;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Mapping;

/// <summary>Преобразуване на заявките за отпуск и размяна към DTO.</summary>
public static class RequestMapping
{
    public static LeaveRequestDto ToDto(this LeaveRequest l) => new()
    {
        Id = l.Id,
        EmployeeId = l.EmployeeId,
        EmployeeName = l.Employee?.FullName ?? string.Empty,
        DepartmentName = l.Employee?.Department?.Name,
        Type = l.Type,
        StartDate = l.StartDate,
        EndDate = l.EndDate,
        Reason = l.Reason,
        Status = l.Status,
        CreatedAt = l.CreatedAt,
        ReviewedByName = l.ReviewedBy?.FullName,
        ReviewedAt = l.ReviewedAt,
        ManagerComment = l.ManagerComment
    };

    public static SwapRequestDto ToDto(this ShiftSwapRequest r) => new()
    {
        Id = r.Id,
        Shift = r.Shift.ToDto(),
        RequesterId = r.RequesterId,
        RequesterName = r.Requester?.FullName ?? string.Empty,
        TargetEmployeeId = r.TargetEmployeeId,
        TargetEmployeeName = r.TargetEmployee?.FullName ?? string.Empty,
        TargetShift = r.TargetShift?.ToDto(),
        Reason = r.Reason,
        Status = r.Status,
        CreatedAt = r.CreatedAt,
        ReviewedByName = r.ReviewedBy?.FullName,
        ReviewedAt = r.ReviewedAt,
        ManagerComment = r.ManagerComment
    };
}
