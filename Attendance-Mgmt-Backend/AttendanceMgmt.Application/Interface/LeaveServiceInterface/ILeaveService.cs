using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface.LeaveServiceInterface;

public interface ILeaveService
{
    Task LeaveRequest (LeaveRequestDto request , int currentUserId);
    Task<LeavePagedResponseDto> GetLeaveGrid (LeaveGridRequestDto request, int currentUserId);
    Task<ManagerLeaveRequestPagedDto> GetLeaveRequest(LeaveGridRequestDto request);
    Task RejectLeaveRequest(LeaveActionRequestdto request , int currentUserId);
    Task CancelLeave(int id);
}
