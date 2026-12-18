using ShiftFlow.Services.Common;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Interfaces;

/// <summary>Отчитане на работното време: вход, изход и корекции.</summary>
public interface ITimeTrackingService
{
    Task<TimeEntryDto?> GetOpenEntryAsync(string employeeId);
    Task<ServiceResult<TimeEntryDto>> ClockInAsync(string employeeId, DateTime? now = null);
    Task<ServiceResult<TimeEntryDto>> ClockOutAsync(string employeeId, string? note, DateTime? now = null);
    Task<List<TimeEntryDto>> GetEntriesAsync(DateTime from, DateTime to, string? employeeId = null, int? departmentId = null);
    Task<TimeEntryDto?> GetByIdAsync(int id);
    Task<ServiceResult> SaveCorrectionAsync(TimeEntryDto entry);
    Task<ServiceResult> DeleteAsync(int id);
}
