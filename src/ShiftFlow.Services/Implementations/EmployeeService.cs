using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShiftFlow.Data;
using ShiftFlow.Data.Entities;
using ShiftFlow.Services.Common;
using ShiftFlow.Services.DTOs;
using ShiftFlow.Services.Mapping;
using ShiftFlow.Services.Interfaces;

namespace ShiftFlow.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<Employee> _users;

    public EmployeeService(ApplicationDbContext db, UserManager<Employee> users)
    {
        _db = db;
        _users = users;
    }

    public async Task<List<EmployeeDto>> GetAllAsync(int? departmentId = null, bool onlyActive = false)
    {
        var q = _db.Users.Include(e => e.Department).Include(e => e.Position).AsQueryable();
        if (departmentId.HasValue) q = q.Where(e => e.DepartmentId == departmentId);
        if (onlyActive) q = q.Where(e => e.IsActive);
        var employees = await q.OrderBy(e => e.FirstName).ThenBy(e => e.LastName).ToListAsync();

        // Ролите се зареждат с една заявка за всички служители.
        var roles = await (from ur in _db.UserRoles
                           join r in _db.Roles on ur.RoleId equals r.Id
                           select new { ur.UserId, r.Name }).ToListAsync();
        return employees
            .Select(e => e.ToDto(roles.FirstOrDefault(r => r.UserId == e.Id)?.Name))
            .ToList();
    }

    public async Task<EmployeeDto?> GetByIdAsync(string id)
    {
        var employee = await _db.Users.Include(e => e.Department).Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return null;
        var role = (await _users.GetRolesAsync(employee)).FirstOrDefault();
        return employee.ToDto(role);
    }

    public async Task<ServiceResult<string>> CreateAsync(EmployeeDto dto, string password)
    {
        if (!Roles.All.Contains(dto.Role)) return ServiceResult<string>.Fail("Невалидна роля.");
        var employee = new Employee { EmailConfirmed = true };
        dto.CopyTo(employee);

        var result = await _users.CreateAsync(employee, password);
        if (!result.Succeeded)
            return ServiceResult<string>.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));

        await _users.AddToRoleAsync(employee, dto.Role);
        return ServiceResult<string>.Ok(employee.Id);
    }

    public async Task<ServiceResult> UpdateAsync(EmployeeDto dto)
    {
        if (!Roles.All.Contains(dto.Role)) return ServiceResult.Fail("Невалидна роля.");
        var existing = await _users.FindByIdAsync(dto.Id);
        if (existing == null) return ServiceResult.Fail("Служителят не е намерен.");

        dto.CopyTo(existing);
        var result = await _users.UpdateAsync(existing);
        if (!result.Succeeded)
            return ServiceResult.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));

        var currentRoles = await _users.GetRolesAsync(existing);
        if (!currentRoles.Contains(dto.Role))
        {
            await _users.RemoveFromRolesAsync(existing, currentRoles);
            await _users.AddToRoleAsync(existing, dto.Role);
        }
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> SetActiveAsync(string id, bool isActive)
    {
        var existing = await _users.FindByIdAsync(id);
        if (existing == null) return ServiceResult.Fail("Служителят не е намерен.");
        existing.IsActive = isActive;
        // Неактивен служител не може да влиза в системата.
        existing.LockoutEnabled = true;
        existing.LockoutEnd = isActive ? null : DateTimeOffset.MaxValue;
        await _users.UpdateAsync(existing);
        return ServiceResult.Ok();
    }
}
