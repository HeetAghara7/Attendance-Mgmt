using AttendanceMgmt.Application.Interface.AttedanceRegularizeREpositoryInterface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories;

public class AttendanceRegularizeRepository : IAttendanceRegularizeRepository
{
    private readonly AppDbContext _context;
    public AttendanceRegularizeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(List<AttendanceRegularize>, int totalCount)> GetAllRegularizedRequest(int take, int skip, RegularizationStatus? status, string search)
    {
        IQueryable<AttendanceRegularize> regularizes = _context.AttendanceRegularizes.AsQueryable();

        if (status.HasValue)
        {
            regularizes = regularizes.Where(x => x.Status == status);
        }
        else
        {
            regularizes = regularizes.Where(x => x.Status == RegularizationStatus.Pending);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchText = search.Trim().ToLower();

            regularizes = regularizes.Where(x =>
                x.Employee.Name.ToLower().Contains(searchText));
        }
        int totalCount = regularizes.Count();
        List<AttendanceRegularize> data = await regularizes
                                            .Include(x=>x.Employee)
                                            .Include(x=>x.Attendance)
                                            .OrderBy(x=>x.RequestedAt)
                                            .Skip(skip)
                                            .Take(take)
                                            .ToListAsync();
        return (data , totalCount);
    }

    public async Task<(List<AttendanceRegularize>, int totalCount)> GetEmployeeAttendanceRegularizeRequest(
        int currentUserId,
        int take,
        int skip,
        RegularizationStatus? status)
    {
        IQueryable<AttendanceRegularize> regularizes = _context.AttendanceRegularizes
        .Where(x => x.EmployeeId == currentUserId);

        if (status.HasValue)
        {
            regularizes = regularizes.Where(x => x.Status == status);
        }
        else
        {
            regularizes = regularizes.Where(x => x.Status == RegularizationStatus.Pending);
        }
        int totalCount = await regularizes.CountAsync();
        List<AttendanceRegularize> attendanceRegularizes = await regularizes
                 .OrderBy(x => x.RequestedAt)
                 .Include(x=>x.Attendance)
                 .Skip(skip)
                 .Take(take)
                 .ToListAsync();
        return (attendanceRegularizes, totalCount);
    }


}
