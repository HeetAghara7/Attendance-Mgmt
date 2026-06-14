using AttendanceMgmt.Application.DTO.ResponseDto;

namespace AttendanceMgmt.Application.Interface;

public interface ILeaveBalanceService
{
    Task<LeaveBalanceResponseDto> GetLeaveBalance(LeaveBalanceRequestDto request);
    Task<List<EmployeeResponseDto>> GetEmployee();
    Task<List<LeaveBalanceResponse>>GetLeaveBalance(int currentUserId);
}
