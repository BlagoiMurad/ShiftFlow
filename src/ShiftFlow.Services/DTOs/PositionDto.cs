namespace ShiftFlow.Services.DTOs;

/// <summary>Длъжност с часова ставка.</summary>
public class PositionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    /// <summary>Брой служители на тази длъжност (само за четене).</summary>
    public int EmployeeCount { get; set; }
}
