using ShiftFlow.Services.Common;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Interfaces;

/// <summary>Служители и техните роли.</summary>
public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync(int? departmentId = null, bool onlyActive = false);
    Task<EmployeeDto?> GetByIdAsync(string id);
    /// <summary>Създава служител с начална парола. Връща Id на новия служител.</summary>
    Task<ServiceResult<string>> CreateAsync(EmployeeDto employee, string password);
    Task<ServiceResult> UpdateAsync(EmployeeDto employee);
    Task<ServiceResult> SetActiveAsync(string id, bool isActive);
}
