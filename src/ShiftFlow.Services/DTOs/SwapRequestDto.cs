using ShiftFlow.Data.Enums;

namespace ShiftFlow.Services.DTOs;

/// <summary>Заявка за размяна: смяната на заявителя и (по избор) смяната на колегата.</summary>
public class SwapRequestDto
{
    public int Id { get; set; }
    public ShiftDto Shift { get; set; } = new();
    public string RequesterId { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string TargetEmployeeId { get; set; } = string.Empty;
    public string TargetEmployeeName { get; set; } = string.Empty;
    /// <summary>Смяната на колегата при размяна; null, когато колегата само поема смяната.</summary>
    public ShiftDto? TargetShift { get; set; }
    public string? Reason { get; set; }
    public RequestStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ReviewedByName { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ManagerComment { get; set; }
}
