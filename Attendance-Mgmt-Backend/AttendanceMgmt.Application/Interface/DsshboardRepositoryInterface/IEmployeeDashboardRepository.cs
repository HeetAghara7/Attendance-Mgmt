using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface.DsshboardRepositoryInterface;

public interface IEmployeeDashboardRepository
{
    Task<LeaveBalance?> GetLatestLeaveBalanceAsync(
        int currentUserId,
        int year
    );

    Task<List<Attendance>> GetAttendanceByMonthAsync(
        int currentUserId,
        int year,
        int month
    );

    Task<List<PublicHoliday>> GetUpcomingHoliday(DateOnly date);

    Task<List<Attendance>> GetPiChartData(int currentUserId , int year , int month);
}
