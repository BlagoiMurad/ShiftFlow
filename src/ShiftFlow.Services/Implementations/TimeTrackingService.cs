using Microsoft.EntityFrameworkCore;
using ShiftFlow.Data;
using ShiftFlow.Data.Entities;
using ShiftFlow.Data.Enums;
using ShiftFlow.Services.Common;
using ShiftFlow.Services.Interfaces;
using ShiftFlow.Services.DTOs;
using ShiftFlow.Services.Mapping;

namespace ShiftFlow.Services.Implementations;

public class TimeTrackingService : ITimeTrackingService
{
    /// <summary>Колко по-рано от началото на смяната може да се отбележи вход.</summary>
    public const int EarlyClockInMinutes = 60;

    private readonly ApplicationDbContext _db;
    public TimeTrackingService(ApplicationDbContext db) => _db = db;

    public async Task<TimeEntryDto?> GetOpenEntryAsync(string employeeId) =>
        (await FindOpenEntryAsync(employeeId))?.ToDto();

    private Task<TimeEntry?> FindOpenEntryAsync(string employeeId) =>
        _db.TimeEntries.Include(t => t.Shift)
            .FirstOrDefaultAsync(t => t.EmployeeId == employeeId && t.ClockOut == null);

    public async Task<ServiceResult<TimeEntryDto>> ClockInAsync(string employeeId, DateTime? now = null)
    {
        var time = now ?? DateTime.Now;
        if (await FindOpenEntryAsync(employeeId) != null)
            return ServiceResult<TimeEntryDto>.Fail("Вече сте отбелязали вход.");

        // Свързваме отчитането с текущата смяна, ако има такава.
        var windowStart = time.AddMinutes(EarlyClockInMinutes);
        var shift = await _db.Shifts
            .Where(s => s.EmployeeId == employeeId && s.Status == ShiftStatus.Planned &&
                        s.Start <= windowStart && s.End > time)
            .OrderBy(s => s.Start)
            .FirstOrDefaultAsync();

        var entry = new TimeEntry { EmployeeId = employeeId, ShiftId = shift?.Id, Shift = shift, ClockIn = time };
        _db.TimeEntries.Add(entry);
        await _db.SaveChangesAsync();
        return ServiceResult<TimeEntryDto>.Ok(entry.ToDto());
    }

    public async Task<ServiceResult<TimeEntryDto>> ClockOutAsync(string employeeId, string? note, DateTime? now = null)
    {
        var entry = await FindOpenEntryAsync(employeeId);
        if (entry == null) return ServiceResult<TimeEntryDto>.Fail("Не сте отбелязали вход.");

        entry.ClockOut = now ?? DateTime.Now;
        entry.Note = note;
        if (entry.Shift != null && entry.ClockOut >= entry.Shift.End.AddMinutes(-30))
            entry.Shift.Status = ShiftStatus.Completed;

        await _db.SaveChangesAsync();
        return ServiceResult<TimeEntryDto>.Ok(entry.ToDto());
    }

    public async Task<List<TimeEntryDto>> GetEntriesAsync(DateTime from, DateTime to, string? employeeId = null, int? departmentId = null)
    {
        var q = _db.TimeEntries.Include(t => t.Employee).ThenInclude(e => e.Department).Include(t => t.Shift)
            .Where(t => t.ClockIn >= from && t.ClockIn < to);
        if (!string.IsNullOrEmpty(employeeId)) q = q.Where(t => t.EmployeeId == employeeId);
        if (departmentId.HasValue) q = q.Where(t => t.Employee.DepartmentId == departmentId);
        return (await q.OrderByDescending(t => t.ClockIn).ToListAsync()).Select(t => t.ToDto()).ToList();
    }

    public async Task<TimeEntryDto?> GetByIdAsync(int id) =>
        (await _db.TimeEntries.Include(t => t.Employee).Include(t => t.Shift).FirstOrDefaultAsync(t => t.Id == id))?.ToDto();

    public async Task<ServiceResult> SaveCorrectionAsync(TimeEntryDto dto)
    {
        var entry = dto.ToEntity();
        if (entry.ClockOut.HasValue && entry.ClockOut <= entry.ClockIn)
            return ServiceResult.Fail("Изходът трябва да е след входа.");
        if (entry.ClockOut.HasValue && (entry.ClockOut.Value - entry.ClockIn).TotalHours > 24)
            return ServiceResult.Fail("Един запис не може да е по-дълъг от 24 часа.");

        bool overlaps = await _db.TimeEntries.AnyAsync(t => t.EmployeeId == entry.EmployeeId && t.Id != entry.Id &&
            t.ClockIn < (entry.ClockOut ?? DateTime.MaxValue) && (t.ClockOut ?? DateTime.MaxValue) > entry.ClockIn);
        if (overlaps) return ServiceResult.Fail("Записът се застъпва с друг запис на служителя.");

        if (entry.Id == 0)
        {
            entry.IsManualCorrection = true;
            _db.TimeEntries.Add(entry);
        }
        else
        {
            var existing = await _db.TimeEntries.FindAsync(entry.Id);
            if (existing == null) return ServiceResult.Fail("Записът не е намерен.");
            existing.ClockIn = entry.ClockIn;
            existing.ClockOut = entry.ClockOut;
            existing.ShiftId = entry.ShiftId;
            existing.Note = entry.Note;
            existing.IsManualCorrection = true;
        }
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var existing = await _db.TimeEntries.FindAsync(id);
        if (existing == null) return ServiceResult.Fail("Записът не е намерен.");
        _db.TimeEntries.Remove(existing);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
