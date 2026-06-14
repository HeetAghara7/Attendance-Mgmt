using AttendanceMgmt.Application.DTO.RequestDto;

namespace AttendanceMgmt.Application.Interface.LeaveServiceInterface;

public interface ILeaveApproveService
{
    Task ApproveLeaveRequest(LeaveActionRequestdto request, int currentUserId);
}
