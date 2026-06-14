using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface;

public interface ILeaveBalanceRepository
{
    Task<List<LeaveBalance>> GetLeaveBalance(LeaveBalanceRequestDto request);
    Task<List<User>> GetEmployee();
    Task<List<LeaveBalance>> GetEmployeeBalances(int currentUserId);
}
