using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface.ReportGenerationRepositoryInterface;

public interface IReportRepository
{
   Task<List<Attendance>> GetAttendanceByYearAsync(int year , int? month);
   Task<List<LeaveBalance>>GetLeaveBalanceByYearAsync(int year , int? month);
}
