using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface;

public interface IUnitOfWork
{
    IGenericRepository<Leave> Leaves { get; }
    IGenericRepository<LeaveBalance> LeaveBalances { get; }
    IGenericRepository<Attendance> Attendances { get; } 
    IGenericRepository<PublicHoliday> PublicHolidays {get; }
    IGenericRepository<User> Users{get ;}
    IGenericRepository<AttendanceRegularize> AttendanceRegularizes{get ;}
    Task<int> SaveChangesAsync();
}
