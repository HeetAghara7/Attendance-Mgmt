using AttendanceMgmt.Application.Interface.DsshboardRepositoryInterface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories.DashboardRepository;

public class ManagerDashboardRepository : IManagerDashboardRepository
{
    private readonly AppDbContext _context;
    public ManagerDashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Leave>> GetMonthlyLeave(DateOnly monthStart, DateOnly monthEnd)
    {
        return await _context.Leaves
        .Include(x => x.User)
        .Where(x =>
            x.Status == LeaveStatus.Approved &&
            x.StartDate <= monthEnd &&
            x.EndDate >= monthStart)
        .ToListAsync();
    }
    public async Task<List<Leave>> GetPendingLeaveRequest()
    {
        return await _context.Leaves.Where(x =>x.Status == LeaveStatus.Pending)
                .Include(x=>x.User).ToListAsync();
    }
    public async Task<List<Attendance>> GetWeeklyAttendance(DateOnly startDate, DateOnly endDate)
    {
        return await _context.Attendances
                .Where(x=>x.Date >=startDate && x.Date <=endDate).ToListAsync();
    }
}
