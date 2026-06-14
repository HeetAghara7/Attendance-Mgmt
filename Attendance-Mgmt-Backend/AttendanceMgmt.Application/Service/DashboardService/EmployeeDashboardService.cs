using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface.DashBoardServiceInterface;
using AttendanceMgmt.Application.Interface.DsshboardRepositoryInterface;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.Service.DashboardService;

public class EmployeeDashboardService : IEmployeeDashboardService
{
    private readonly IEmployeeDashboardRepository _dashboardRepository;
    public EmployeeDashboardService(IEmployeeDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }
    public async Task<EmployeeDashboardSummaryDto> GetDashboardSummaryAsync(int currentUserId)
    {
        int currentYear = DateTime.Today.Year;
        int currentMonth = DateTime.Today.Month;

        var leaveBalance =
            await _dashboardRepository
                .GetLatestLeaveBalanceAsync(
                    currentUserId,
                    currentYear
                );

        var attendance =
            await _dashboardRepository
                .GetAttendanceByMonthAsync(
                    currentUserId,
                    currentYear,
                    currentMonth
                );

        int availableLeave = 0;
        int usedLeave = 0;

        if (leaveBalance != null)
        {
            availableLeave =
                leaveBalance.TotalPaidLeave -
                leaveBalance.UsedPaidLeave;

            usedLeave =
                leaveBalance.UsedPaidLeave;
        }

        return new EmployeeDashboardSummaryDto
        {
            AvailablePaidLeave = availableLeave,

            UsedPaidLeave = usedLeave,

            PresentDays = attendance.Count(x =>
                x.Status == AttendanceStatus.Present),

            AbsentDays = attendance.Count(x =>
                x.Status == AttendanceStatus.Absent),

            FirstHalfDays = attendance.Count(x =>
                x.Status == AttendanceStatus.FirstHalf),

            SecondHalfDays = attendance.Count(x =>
                x.Status == AttendanceStatus.SecondHalf)
        };

    }

    public async Task<AttendancePieChartDto> GetPieChartData(int currentUserId)
    {
        DateTime today = DateTime.Now;

        List<Attendance> attendances = await _dashboardRepository.GetPiChartData(currentUserId,
                            today.Year, today.Month);

        AttendancePieChartDto response =
        new AttendancePieChartDto
        {
            Present = attendances.Count(x =>
                x.Status == AttendanceStatus.Present),

            Absent = attendances.Count(x =>
                x.Status == AttendanceStatus.Absent),

            FirstHalf = attendances.Count(x =>
                x.Status == AttendanceStatus.FirstHalf),

            SecondHalf = attendances.Count(x =>
                x.Status == AttendanceStatus.SecondHalf),
        };
        return response;
    }


    public async Task<List<EmployeeDashboardHolidayResponseDto>> GetUpcomingHoliday()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        List<PublicHoliday> holiday = await _dashboardRepository.GetUpcomingHoliday(today);

        List<EmployeeDashboardHolidayResponseDto> response = holiday.Select(x => new EmployeeDashboardHolidayResponseDto
        {
            Name = x.Name,
            Date = x.Date
        }).ToList();

        return response;
    }

}
