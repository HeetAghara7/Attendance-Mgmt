using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories.LeaveBalanceRepository;

public class LeaveBalanceRepository : ILeaveBalanceRepository
{
    private readonly AppDbContext _context;
    public LeaveBalanceRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<User>> GetEmployee()
    {
        return _context.Users.Where(x => x.IsActive == true && x.Role == UserRole.Employe).ToListAsync();
    }

    public async Task<List<LeaveBalance>> GetLeaveBalance(LeaveBalanceRequestDto request)
    {
        List<LeaveBalance> leave = await _context.LeaveBalances.Where(x => x.Year == request.Year &&
                                    x.EmployeeId == request.EmployeeId)
                                    .ToListAsync();
        return leave;
    }

    public async Task<List<LeaveBalance>>GetEmployeeBalances(int employeeId)
    {
        return await _context.LeaveBalances
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x=>x.Year)
            .Take(5)
            .OrderBy(x=>x.Year)
            .ToListAsync();
    }
}
