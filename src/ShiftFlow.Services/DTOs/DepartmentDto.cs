namespace ShiftFlow.Services.DTOs;

/// <summary>Отдел, както го вижда потребителският интерфейс.</summary>
public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int MinStaffPerShift { get; set; } = 1;
    /// <summary>Брой служители в отдела (само за четене).</summary>
    public int EmployeeCount { get; set; }
}
