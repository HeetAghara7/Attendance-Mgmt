using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Interface.AttendanceServiceInterface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using AttendanceMgmt.Domain.Exceptions;

namespace AttendanceMgmt.Application.Service.AttendanceServices;

public class EmployeeAttendanceService : IEmployeeAttendance
{
    private readonly IUnitOfWork _uow;
    private readonly IAttendanceRepository _attendanceRepository;

    public EmployeeAttendanceService(IUnitOfWork uow, IAttendanceRepository attendanceRepository)
    {
        _uow = uow;
        _attendanceRepository = attendanceRepository;
    }
    public const string PUBLICHOLIDAY = "Public Holiday";
    public const string WEEKEND = "Weekend";
    public const string WORKING = "Working";
    public async Task<AttendanceDetailResponseDto> GetEmployeeAttendance(EmployeeAttendaceDetailDto request)
    {
        User? user = await _uow.Users.GetByIdAsync(request.EmployeeId);
        if (user == null)
        {
            throw new NotFoundException(ConfigItems.Usernotfound);
        }
        List<Attendance> attendances = await _attendanceRepository.GetAttendanceDetails(request);

        List<PublicHoliday> publicHolidays = await _attendanceRepository.GetPublicHolidays(request.Month, request.Year);

        List<Leave> leaves = await _attendanceRepository.GetLeaves(request.Month, request.Year, request.EmployeeId);

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        DateOnly startDate = new(request.Year, request.Month, 1);
        DateOnly endDate = startDate.AddMonths(1);

        AttendanceDetailResponseDto response = new()
        {
            EmployeeName = user.Name,
            Days = new()
        };

        for (DateOnly date = startDate; date < endDate; date = date.AddDays(1))
        {
            EmployeeAttendanceGrid dto = new()
            {
                Date = date
            };

            Attendance? attendance = attendances.FirstOrDefault(x => x.Date == date);

            Leave? leave = leaves.FirstOrDefault(x => x.StartDate <= date && x.EndDate >= date);

            if (attendance != null)
            {
                dto.Status = attendance.Status.ToString();
                dto.type = attendance.AttendanceType.ToString();

                if (attendance.Status != AttendanceStatus.Absent)
                {
                    response.PresentDays++;
                }
                else
                {
                    response.AbsentDays++;
                }
                if (leave != null)
                {
                    dto.Leave = leave.Type.ToString();
                }
                response.Days.Add(dto);
                continue;
            }
            if (leave != null)
            {
                dto.Leave = leave.Type.ToString();
            }

            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                dto.type = WEEKEND;
                response.WeekendDays++;
                dto.Leave = null;
                response.Days.Add(dto);
                continue;
            }

            PublicHoliday? holiday = publicHolidays.FirstOrDefault(x => x.Date == date);
            if (holiday != null)
            {
                dto.type = PUBLICHOLIDAY;
                dto.Holiday = holiday.Name;
                response.HolidayDays++;
                dto.Leave = null;
                response.Days.Add(dto);
                continue;
            }
            dto.Date = date;
            response.Days.Add(dto);

        }
        response.TotalWorkingDays = response.PresentDays + response.AbsentDays;
        return response;
    }

}
