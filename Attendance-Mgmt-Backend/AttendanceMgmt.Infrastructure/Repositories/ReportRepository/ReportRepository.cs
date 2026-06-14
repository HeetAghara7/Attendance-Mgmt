using AttendanceMgmt.Application.Interface.ReportGenerationRepositoryInterface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _context;
    public ReportRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Attendance>> GetAttendanceByYearAsync(int year, int? month)
    {
        IQueryable<Attendance> query =
        _context.Attendances
            .Include(x => x.Employee)
            .Where(x => x.Date.Year == year);

        if (month.HasValue)
        {
            query = query
                .Where(x => x.Date.Month == month.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<List<LeaveBalance>> GetLeaveBalanceByYearAsync(int year, int? month)
    {
        return await _context.LeaveBalances
        .Include(x => x.User)
        .Where(x => x.Year == year )
        .ToListAsync();
    }

}
