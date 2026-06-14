using AttendanceMgmt.Application.DTO.ResponseDto;

namespace AttendanceMgmt.Application.Interface.DashBoardServiceInterface;

public interface IEmployeeDashboardService
{
     Task<EmployeeDashboardSummaryDto>GetDashboardSummaryAsync(int currentUserId);
     Task<List<EmployeeDashboardHolidayResponseDto>>GetUpcomingHoliday();
     Task<AttendancePieChartDto> GetPieChartData(int currentUserId);
}
