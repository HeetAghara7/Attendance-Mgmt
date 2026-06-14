using System.Security.Cryptography.X509Certificates;
using AttendanceMgmt.Application.Interface.DsshboardRepositoryInterface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories.DashboardRepository;

public class EmployeeDashboardRepository : IEmployeeDashboardRepository
{
    private readonly AppDbContext _context;
    public EmployeeDashboardRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<LeaveBalance?> GetLatestLeaveBalanceAsync(int currentUserId,int year )
    {
        return await _context.LeaveBalances
            .Where(x =>
                x.EmployeeId == currentUserId &&
                x.Year == year)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Attendance>> GetAttendanceByMonthAsync(int currentUserId,int year,int month)
    {
        return await _context.Attendances
            .Where(x =>
                x.EmployeeId == currentUserId &&
                x.Date.Year == year &&
                x.Date.Month == month)
            .ToListAsync();
    }

    public async Task<List<PublicHoliday>> GetUpcomingHoliday(DateOnly date)
    {
        return await _context.PublicHolidays.Where(x=>x.Date > date
                        && x.Date.Year == date.Year)
                            .ToListAsync();
    }

    public async Task<List<Attendance>> GetPiChartData(int currentUserId, int year, int month)
    {
        return await _context.Attendances.Where(x=>x.EmployeeId==currentUserId 
                        && x.Date.Month == month 
                        && x.Date.Year == year).ToListAsync();
    }

}
