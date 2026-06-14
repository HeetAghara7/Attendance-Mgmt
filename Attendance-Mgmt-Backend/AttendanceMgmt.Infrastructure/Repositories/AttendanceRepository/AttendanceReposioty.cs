using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using AttendanceMgmt.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories;

public class AttendanceReposioty : IAttendanceRepository
{
    private readonly AppDbContext _context;
    public AttendanceReposioty(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PublicHoliday>> GetPublicHolidays(int month, int year)
    {
        return await _context.PublicHolidays.Where(x => x.Date.Month == month && x.Date.Year == year).ToListAsync();
    }

    public async Task<List<Attendance>> GetUserAttendance(int month, int year, int id)
    {
        bool isUserActive = await _context.Users
       .AnyAsync(x => x.Id == id && x.IsActive);

        if (!isUserActive)
        {
            throw new NotFoundException(ConfigItems.Usernotfound);
        }

        return await _context.Attendances
            .Where(x =>
                x.Date.Month == month &&
                x.Date.Year == year &&
                x.EmployeeId == id)
            .ToListAsync();
    }
    public async Task<bool> CheckAttendaceExistance(FillAttendanceRequestDto attendance, int userid)
    {
        bool exists = await _context.Attendances.AnyAsync(x => x.EmployeeId == userid && x.Date == attendance.Date);
        if (exists)
        {
            return true;
        }
        return false;
    }

    public async Task<List<Attendance>> GetAttendanceDetails(EmployeeAttendaceDetailDto request)
    {
        List<Attendance> attendances = await _context.Attendances
                        .Where(x => x.Date.Month == request.Month &&
                                    x.Date.Year == request.Year &&
                                    x.EmployeeId == request.EmployeeId)
                        .ToListAsync();

        return attendances;
    }
    public async Task<List<Leave>> GetLeaves(int month, int year, int id)
    {
        DateOnly startOfMonth = new DateOnly(year, month, 1);
        DateOnly endOfMonth = startOfMonth.AddMonths(1);

        List<Leave> leaves = await _context.Leaves
            .Where(x =>
                x.EmployeeId == id &&
                x.Status == LeaveStatus.Approved &&
                x.StartDate <= endOfMonth &&
                x.EndDate >= startOfMonth
            )
            .ToListAsync();

        return leaves;
    }
}