using AttendanceMgmt.Application.DTO.ResponseDto;

namespace AttendanceMgmt.Application.Interface.DashBoardServiceInterface;

public interface IManagerDashboardService
{
    Task<List<HighestLeaveEmployeeResponse>> GetEmployeeWithHighestLeave();
    Task<List<WeeklyAttendanceChartDto>> GetWeeklyAttendanceData();
    Task<List<PendingLeaveResponseDto>>GetPendingLeaveRequest();
}
