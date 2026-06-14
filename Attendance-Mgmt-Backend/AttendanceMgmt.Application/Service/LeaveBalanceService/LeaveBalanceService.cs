using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Exceptions;

namespace AttendanceMgmt.Application.Service.LeaveBalanceService;

public class LeaveBalanceService : ILeaveBalanceService
{
    private readonly ILeaveBalanceRepository _leaveRepository;
    private readonly IUnitOfWork _uow;
    public LeaveBalanceService(ILeaveBalanceRepository leaveBalanceRepository, IUnitOfWork uow)
    {
        _leaveRepository = leaveBalanceRepository;
        _uow = uow;
    }

    public async Task<List<EmployeeResponseDto>> GetEmployee()
    {
        List<User> users = await _leaveRepository.GetEmployee();
        List<EmployeeResponseDto> response = users.Select(x => new EmployeeResponseDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
        return response;
    }


    public async Task<LeaveBalanceResponseDto> GetLeaveBalance(LeaveBalanceRequestDto request)
    {
        List<LeaveBalance> leaveBalances = await _leaveRepository.GetLeaveBalance(request);

        if (!leaveBalances.Any())
        {
            throw new NotFoundException(ConfigItems.LeaveBalanceNotAvailable);
        }
        User? user = await _uow.Users.GetByIdAsync(request.EmployeeId);

        LeaveBalanceResponseDto response = new LeaveBalanceResponseDto
        {
            id = request.EmployeeId,
            Year = request.Year,
            Name = user?.Name ?? ""
        };
        foreach (LeaveBalance leave in leaveBalances)
        {
            LeaveBalanceResponse balance = new LeaveBalanceResponse
            {
                
                AllocatedPaidLeave = leave.AllocatedPaidLeave,
                CarryForwardPaidLeave = leave.CarryForwardPaidLeave,
                TotalPaidLeave = leave.TotalPaidLeave,
                UsedPaidLeave = leave.UsedPaidLeave,
                UsedUnpaidLeave = leave.UsedUnpaidLeave
            };
            response.Balances.Add(balance);
        }
        return response;
    }

    public async Task<List<LeaveBalanceResponse>> GetLeaveBalance(int currentUserId)
    {
        List<LeaveBalance> balances = await _leaveRepository.GetEmployeeBalances(currentUserId);
        List<LeaveBalanceResponse> response = balances.Select(x => new LeaveBalanceResponse
        {
            Year = x.Year,
            AllocatedPaidLeave = x.AllocatedPaidLeave,
            CarryForwardPaidLeave = x.CarryForwardPaidLeave,
            TotalPaidLeave = x.TotalPaidLeave,
            UsedPaidLeave = x.UsedPaidLeave,
            UsedUnpaidLeave = x.UsedUnpaidLeave
        }).ToList();
        return response;
    }

}
