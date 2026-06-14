using AttendanceMgmt.Application.DTO.RequestDto;

namespace AttendanceMgmt.Application.Interface.AttendanceServiceInterface;

public interface IFillAttendanceService
{
    Task<bool> FillAttendance(FillAttendanceRequestDto request, int userId);

}
