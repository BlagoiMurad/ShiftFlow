using ShiftFlow.Services.Common;
using ShiftFlow.Services.DTOs;

namespace ShiftFlow.Web.Models;

public class DashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public bool IsManager { get; set; }
    public DashboardStatsDto? Stats { get; set; }
    public List<ShiftDto> TodayShifts { get; set; } = new();
    public List<ShiftDto> MyUpcomingShifts { get; set; } = new();
    public TimeEntryDto? OpenEntry { get; set; }
    public int MyPendingColleagueRequests { get; set; }
    public double MyWeekPlannedHours { get; set; }
    public double MyWeekWorkedHours { get; set; }
    public int PaidLeaveDaysLeft { get; set; }
}
