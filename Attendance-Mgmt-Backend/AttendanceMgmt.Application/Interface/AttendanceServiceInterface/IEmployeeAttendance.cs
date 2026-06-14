using AttendanceMgmt.Application.DTO.RequestDto;

namespace AttendanceMgmt.Application.Interface.AttendanceServiceInterface;

public interface IEmployeeAttendance
{
    Task<AttendanceDetailResponseDto> GetEmployeeAttendance(EmployeeAttendaceDetailDto request);
}
