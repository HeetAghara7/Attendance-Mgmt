using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface.DashBoardServiceInterface;
using AttendanceMgmt.Application.Interface.DsshboardRepositoryInterface;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.Service.DashboardService;

public class ManagerDashboardService : IManagerDashboardService
{
    private readonly IManagerDashboardRepository _dashboardRepository;
    public ManagerDashboardService(IManagerDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }
    public async Task<List<HighestLeaveEmployeeResponse>> GetEmployeeWithHighestLeave()
    {
        DateTime Today = DateTime.Today;
        DateOnly monthStart = new(Today.Year, Today.Month, 1);
        DateOnly monthEnd = monthStart.AddMonths(1).AddDays(-1);

        List<Leave> leaves = await _dashboardRepository.GetMonthlyLeave(monthStart, monthEnd);

        List<HighestLeaveEmployeeResponse> response = leaves
        .GroupBy(x => new
        {
            x.EmployeeId,
            x.User.Name
        })
        .Select(group => new HighestLeaveEmployeeResponse
        {
            Id = group.Key.EmployeeId,
            Name = group.Key.Name,
            Leave = group.Sum(leave =>
            {
                DateOnly actualStart =
                    leave.StartDate > monthStart
                        ? leave.StartDate
                        : monthStart;

                DateOnly actualEnd =
                    leave.EndDate < monthEnd
                        ? leave.EndDate
                        : monthEnd;

                return actualEnd.DayNumber
                     - actualStart.DayNumber + 1;
            })
        })
        .OrderByDescending(x => x.Leave)
        .Take(5)
        .ToList();

        return response;
    }

    public async Task<List<PendingLeaveResponseDto>> GetPendingLeaveRequest()
    {
        List<Leave> leaves = await _dashboardRepository.GetPendingLeaveRequest();
        List<PendingLeaveResponseDto> response = leaves.Select(x => new PendingLeaveResponseDto
        {
            Name = x.User.Name,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            TotalDays = x.TotalDays
        }).ToList();
        return response;
    }

    public async Task<List<WeeklyAttendanceChartDto>> GetWeeklyAttendanceData()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        int diff = today.DayOfWeek == DayOfWeek.Sunday ? 6 :
                    (int)today.DayOfWeek - 1;

        DateOnly StartDate = today.AddDays(-diff);
        DateOnly EndDate = StartDate.AddDays(6);

        List<Attendance> attendances = await _dashboardRepository
                .GetWeeklyAttendance(StartDate, EndDate);

        List<WeeklyAttendanceChartDto> response = attendances
                .GroupBy(x => x.Date)
                .OrderBy(x => x.Key)
                .Select(s => new WeeklyAttendanceChartDto
                {
                    Day = s.Key.DayOfWeek.ToString(),

                    PresentCount = s.Count(x =>
                        x.Status == AttendanceStatus.Present),

                    AbsentCount = s.Count(x =>
                        x.Status == AttendanceStatus.Absent),

                    HalfDayCount = s.Count(x =>
                        x.Status == AttendanceStatus.FirstHalf ||
                        x.Status == AttendanceStatus.SecondHalf)
                }).ToList();

        return response;
    }

}
