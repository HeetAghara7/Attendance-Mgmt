using AttendanceMgmt.Application.Interface.LeaveRepositoryInterface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories.LeaveRepository;

public class LeaveRepository : ILeaveRepository
{
    private readonly AppDbContext _context;
    public LeaveRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Leave> items, int totalRecords)> GetLeaveAsync(int? month, int? year, LeaveStatus? status, int skip, int take, int currentUserId)
    {
        IQueryable<Leave> query = _context.Leaves
        .Where(x => x.EmployeeId == currentUserId);

        if (month.HasValue)
        {
            query = query.Where(x => x.StartDate.Month == month.Value);
        }
        if (year.HasValue)
        {
            query = query.Where(x => x.StartDate.Year == year.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }
        else
        {
            query = query.Where(x => x.Status == LeaveStatus.Pending);
        }

        int totalCount = await query.CountAsync();

        List<Leave> leave = await query
            .OrderBy(x => x.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return (leave, totalCount);
    }

    public async Task<(List<Leave> leave, int tptalRecoreds)> GetLeaveRequest(int? month, int? year, int skip, int take, string? search, LeaveStatus? status)
    {
        IQueryable<Leave> query =
         _context.Leaves.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }
        else
        {
            query = query.Where(x => x.Status == LeaveStatus.Pending);
        }
        if (month != null)
        {
            query = query.Where(x => x.StartDate.Month == month);
        }
        if (year != null)
        {
            query = query.Where(x => x.StartDate.Year == year);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchText = search.Trim().ToLower();

            query = query.Where(x =>
                x.User.Name.ToLower().Contains(searchText));
        }


        int totalRecords = await query.CountAsync();

        List<Leave> leaves = await query
                            .Include(x => x.User)
                            .OrderBy(x => x.CreatedAt)
                            .Skip(skip)
                            .Take(take)
                            .ToListAsync();

        return (leaves, totalRecords);
    }

}
