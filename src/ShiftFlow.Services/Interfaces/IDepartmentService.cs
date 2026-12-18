using ShiftFlow.Services.DTOs;
using ShiftFlow.Services.Common;

namespace ShiftFlow.Services.Interfaces;

/// <summary>Отдели: преглед, създаване, редакция и изтриване.</summary>
public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(DepartmentDto department);
    Task<ServiceResult> UpdateAsync(DepartmentDto department);
    Task<ServiceResult> DeleteAsync(int id);
}
