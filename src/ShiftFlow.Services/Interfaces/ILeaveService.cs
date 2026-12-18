using ShiftFlow.Data.Enums;
using ShiftFlow.Services.Common;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Interfaces;

/// <summary>Заявки за отпуск и лимит на платения отпуск.</summary>
public interface ILeaveService
{
    Task<List<LeaveRequestDto>> GetForEmployeeAsync(string employeeId);
    Task<List<LeaveRequestDto>> GetAllAsync(RequestStatus? status = null);
    Task<LeaveRequestDto?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(LeaveRequestDto request);
    Task<ServiceResult> ReviewAsync(int requestId, string managerId, bool approve, string? comment);
    Task<ServiceResult> CancelAsync(int requestId, string employeeId);
    /// <summary>Колко дни платен отпуск е използвал служителят през годината.</summary>
    Task<int> GetUsedPaidDaysAsync(string employeeId, int year);
}
