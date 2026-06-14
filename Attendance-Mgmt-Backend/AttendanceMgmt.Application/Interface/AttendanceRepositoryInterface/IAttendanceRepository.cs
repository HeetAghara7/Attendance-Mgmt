using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface;

public interface IAttendanceRepository
{
    Task<List<Attendance>> GetUserAttendance (int month , int year , int id);
    Task<List<PublicHoliday>> GetPublicHolidays(int month, int year);
    Task<bool> CheckAttendaceExistance (FillAttendanceRequestDto attendance , int id);
    Task<List<Attendance>> GetAttendanceDetails (EmployeeAttendaceDetailDto request);
    Task<List<Leave>> GetLeaves(int month,int year,int id);
}