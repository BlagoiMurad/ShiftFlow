using ShiftFlow.Services.DTOs;
using ShiftFlow.Services.Common;

namespace ShiftFlow.Services.Interfaces;

/// <summary>Длъжности и часови ставки.</summary>
public interface IPositionService
{
    Task<List<PositionDto>> GetAllAsync();
    Task<PositionDto?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(PositionDto position);
    Task<ServiceResult> UpdateAsync(PositionDto position);
    Task<ServiceResult> DeleteAsync(int id);
}
