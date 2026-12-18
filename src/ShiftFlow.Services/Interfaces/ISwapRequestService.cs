using ShiftFlow.Services.Common;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Interfaces;

/// <summary>Заявки за размяна на смени с двойно одобрение.</summary>
public interface ISwapRequestService
{
    Task<List<SwapRequestDto>> GetForEmployeeAsync(string employeeId);
    Task<List<SwapRequestDto>> GetPendingForManagerAsync();
    Task<List<SwapRequestDto>> GetAllAsync();
    Task<SwapRequestDto?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(string requesterId, int shiftId, string targetEmployeeId, int? targetShiftId, string? reason);
    Task<ServiceResult> RespondAsColleagueAsync(int requestId, string employeeId, bool accept);
    Task<ServiceResult> ReviewAsync(int requestId, string managerId, bool approve, string? comment);
    Task<ServiceResult> CancelAsync(int requestId, string requesterId);
}
