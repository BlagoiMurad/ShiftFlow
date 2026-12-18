namespace ShiftFlow.Services.DTOs;

/// <summary>Служител с отдел, длъжност и роля. Не съдържа данни за вход (парола, хеш и т.н.).</summary>
public class EmployeeDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int? PositionId { get; set; }
    public string? PositionName { get; set; }
    public DateTime HireDate { get; set; } = DateTime.Today;
    public int WeeklyHours { get; set; } = 40;
    public bool IsActive { get; set; } = true;
    /// <summary>Роля в системата: Admin, Manager или Employee.</summary>
    public string Role { get; set; } = "Employee";
}
