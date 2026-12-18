namespace ShiftFlow.Services.DTOs;

/// <summary>Запис за отработено време (вход и изход) с данните за смяната.</summary>
public class TimeEntryDto
{
    public int Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public int? ShiftId { get; set; }
    public DateTime? ShiftStart { get; set; }
    public DateTime? ShiftEnd { get; set; }
    public DateTime ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }
    public string? Note { get; set; }
    /// <summary>Записът е въведен или коригиран ръчно от управител.</summary>
    public bool IsManualCorrection { get; set; }
    /// <summary>Входът е повече от 5 минути след началото на смяната.</summary>
    public bool IsLate { get; set; }

    public double WorkedHours => ClockOut.HasValue ? (ClockOut.Value - ClockIn).TotalHours : 0;
}
