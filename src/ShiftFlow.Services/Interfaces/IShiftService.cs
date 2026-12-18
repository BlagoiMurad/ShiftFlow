using ShiftFlow.Services.Common;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Interfaces;

/// <summary>Смени и проверка на бизнес правилата за графика.</summary>
public interface IShiftService
{
    Task<List<ShiftDto>> GetForPeriodAsync(DateTime from, DateTime to, int? departmentId = null, string? employeeId = null);
    Task<ShiftDto?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(ShiftDto shift);
    Task<ServiceResult> UpdateAsync(ShiftDto shift);
    Task<ServiceResult> DeleteAsync(int id);
    /// <summary>Копира всички смени от една седмица в следващата (бързо планиране).</summary>
    Task<ServiceResult<int>> CopyWeekAsync(DateTime sourceWeekStart, int? departmentId);
    /// <summary>Проверява смяната спрямо бизнес правилата. Връща грешка или null.</summary>
    Task<string?> ValidateAsync(ShiftDto shift, IEnumerable<int>? ignoreShiftIds = null);
}
