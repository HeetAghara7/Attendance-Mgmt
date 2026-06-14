using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;

namespace AttendanceMgmt.Application.Interface;

public interface IAttendanceRegularizeService
{
    Task CreateAattendanceRequest(AttendaceRegularizeRequestDto request , int currentUserId);
    Task<AttendaceRegularizePagedDto> GetAttendanceRegularizeGrid(AttendanceRegularizeGridRequestDto request , int currentUserId);
    Task<AttendaceRegularizePagedDto> GetAllRegularizedRequest(AttendanceRegularizeGridRequestDto request);
    Task CancelRegularizeRequest(int id);
    Task RejectLeave(LeaveActionRequestdto request, int currentUserId);
    Task ApproveRequest(LeaveActionRequestdto request , int currentUserId);
}
