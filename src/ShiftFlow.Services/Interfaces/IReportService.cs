using ShiftFlow.Services.Common;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Services.Interfaces;

/// <summary>Справки и обобщение за таблото.</summary>
public interface IReportService
{
    Task<List<ReportRowDto>> GetHoursReportAsync(DateTime from, DateTime to, int? departmentId = null);
    Task<DashboardStatsDto> GetDashboardStatsAsync();
}
