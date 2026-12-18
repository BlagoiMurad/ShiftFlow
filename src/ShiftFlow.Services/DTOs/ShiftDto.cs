using ShiftFlow.Data.Enums;

namespace ShiftFlow.Services.DTOs;

/// <summary>Смяна в графика с имената на служителя и отдела.</summary>
public class ShiftDto
{
    public int Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    /// <summary>Почивка в минути, която не се брои за работно време.</summary>
    public int BreakMinutes { get; set; }
    public string? Notes { get; set; }
    public ShiftStatus Status { get; set; } = ShiftStatus.Planned;

    public double PlannedHours => Math.Max(0, (End - Start).TotalHours - BreakMinutes / 60.0);
}
