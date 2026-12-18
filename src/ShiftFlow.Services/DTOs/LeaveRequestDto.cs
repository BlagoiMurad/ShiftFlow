using ShiftFlow.Data.Enums;

namespace ShiftFlow.Services.DTOs;

/// <summary>Заявка за отпуск с имената на служителя и на одобрилия управител.</summary>
public class LeaveRequestDto
{
    public int Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public LeaveType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.PendingManager;
    public DateTime CreatedAt { get; set; }
    public string? ReviewedByName { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ManagerComment { get; set; }

    /// <summary>Брой календарни дни, включително началния и крайния.</summary>
    public int Days => (EndDate.Date - StartDate.Date).Days + 1;
}
