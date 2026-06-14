using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Interface.AttendanceServiceInterface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using AttendanceMgmt.Domain.Exceptions;

namespace AttendanceMgmt.Application.Service.AttendanceServices;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IUnitOfWork _uow;
    public AttendanceService(IAttendanceRepository attendanceRepository, IUnitOfWork uow)
    {
        _attendanceRepository = attendanceRepository;
        _uow = uow;
    }
    public const string PUBLICHOLIDAY = "Public Holiday";
    public const string WEEKEND = "Weekend";
    public const string WORKING = "Working";
    public async Task<MonthlyAttendanceResponseDto> GetEmployeeAttendance(int month, int year, int id)
    {
        if (year > DateTime.Now.Year)
        {
            throw new BadRequestException(ConfigItems.InvalidYear);
        }
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        DateOnly startDate = new DateOnly(year, month, 1);
        DateOnly endDate = new DateOnly(year, month, DateTime.DaysInMonth(year, month));

        List<PublicHoliday> publicHolidays = await _attendanceRepository
            .GetPublicHolidays(month, year);

        List<Attendance> attendances = await _attendanceRepository
            .GetUserAttendance(month, year, id);

        List<Leave> leaves = await _attendanceRepository.GetLeaves(month, year, id);

        MonthlyAttendanceResponseDto response = new MonthlyAttendanceResponseDto
        {
            EmployeeId = id,
            Month = $"{year}-{month:D2}"
        };

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            PublicHoliday? holiday = publicHolidays.FirstOrDefault(x => x.Date == date);
            Attendance? attendance = attendances.FirstOrDefault(x => x.Date == date);
            Leave? leave = leaves.FirstOrDefault(x => x.StartDate <= date && x.EndDate >= date);

            AttendanceResponsedto dto = new AttendanceResponsedto
            {
                Date = date
            };
            if (holiday != null)
            {
                dto.DayType = PUBLICHOLIDAY;
                dto.HolidayName = holiday.Name;
            }
            else if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                dto.DayType = WEEKEND;
            }
            else
            {
                dto.DayType = WORKING;
            }
            if (attendance != null)
            {
                dto.AttendanceId = attendance.Id;
                dto.Status = attendance.Status.ToString();
                dto.AttendanceType = attendance.AttendanceType.ToString();
            }
            if (leave != null && dto.DayType == WORKING)
            {
                dto.LeaveType = leave.Type.ToString();
            }

            dto.IsMarkable = attendance == null && date == today && dto.DayType == WORKING && leave?.Type != LeaveType.FullDay;
            dto.IsEditable = attendance != null && date <= today && date >= today.AddDays(-2);

            response.Days.Add(dto);

        }
        return response;
    }
}