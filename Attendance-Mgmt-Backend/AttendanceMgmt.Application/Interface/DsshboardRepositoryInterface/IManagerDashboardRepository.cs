using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface.DsshboardRepositoryInterface;

public interface IManagerDashboardRepository
{
    Task<List<Leave>> GetPendingLeaveRequest();
    Task<List<Attendance>> GetWeeklyAttendance(DateOnly startDate , DateOnly endDate); 
    Task<List<Leave>> GetMonthlyLeave(DateOnly monthStart , DateOnly endMonth);
}
