using System;
using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;

namespace AttendanceMgmt.Application.Interface.AttendanceServiceInterface;

public interface IAttendanceService
{
    Task<MonthlyAttendanceResponseDto> GetEmployeeAttendance(int month, int year , int id) ;

}