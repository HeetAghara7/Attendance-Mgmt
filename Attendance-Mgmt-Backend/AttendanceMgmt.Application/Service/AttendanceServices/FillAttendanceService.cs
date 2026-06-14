using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Interface.AttendanceServiceInterface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using AttendanceMgmt.Domain.Exceptions;

namespace AttendanceMgmt.Application.Service.AttendanceServices;

public class FillAttendanceService : IFillAttendanceService
{
    private readonly IUnitOfWork _uow;
    private readonly IAttendanceRepository _attendanceRepository;
    public FillAttendanceService(IUnitOfWork uow, IAttendanceRepository attendanceRepository)
    {
        _uow = uow;
        _attendanceRepository = attendanceRepository;
    }
    public async Task<bool> FillAttendance(FillAttendanceRequestDto request, int userId)
    {
        DateOnly now = DateOnly.FromDateTime(DateTime.Now);

        if (request.Date != now)
        {
            throw new BadRequestException(ConfigItems.InvalidDate);
        }
        bool exists = await _attendanceRepository.CheckAttendaceExistance(request, userId);
        if (exists)
        {
            throw new ConflictException(ConfigItems.AlreadyAttendanceFilled);
        }

        bool isHoliday = await _uow.PublicHolidays.ExistsAsync(x => x.Date == request.Date);
        if (isHoliday)
        {
            throw new ConflictException(ConfigItems.HolidayExists);
        }

        Leave? leave = await _uow.Leaves.FirstOrDefaultAsync(
                x => x.StartDate <= request.Date
                && x.EndDate >= request.Date
                && x.EmployeeId == userId
                && x.Status == LeaveStatus.Approved
            );

        if ((request.AttendanceStatus == AttendanceStatus.FirstHalf ||
            request.AttendanceStatus == AttendanceStatus.SecondHalf) && leave == null)
        {
            throw new BadRequestException(ConfigItems.NotHaveApprovedLeave);
        }

        if (leave != null)
        {
            if (leave.Type == LeaveType.FullDay)
            {
                throw new ConflictException(ConfigItems.LeaveAvailable);
            }
            if (leave.Type == LeaveType.FirstHalf)
            {
                if (request.AttendanceStatus != AttendanceStatus.SecondHalf)
                {
                    throw new ConflictException(ConfigItems.SecondHalfAllowed);
                }
            }
            if (leave.Type == LeaveType.SecondHalf)
            {
                if (request.AttendanceStatus != AttendanceStatus.FirstHalf)
                {
                    throw new ConflictException(ConfigItems.FirsrtHalfAllowed);
                }
            }
        }
        if (request.AttendanceStatus == AttendanceStatus.Absent)
        {
            await UpdateLeaveBalanceForAbsent(userId, request.Date);
        }

        Attendance Attendance = new Attendance
        {
            EmployeeId = userId,
            Status = request.AttendanceStatus,
            CreatedAt = DateTime.UtcNow,
            AttendanceType = request.AttendanceStatus != AttendanceStatus.Absent ? request.AttendanceType : null,
            Date = request.Date
        };
        await _uow.Attendances.AddAsync(Attendance);
        await _uow.SaveChangesAsync();
        return true;
    }

    private async Task UpdateLeaveBalanceForAbsent(int userId,DateOnly date)
    {
        LeaveBalance? leaveBalance =
            await _uow.LeaveBalances.FirstOrDefaultAsync(
                x => x.EmployeeId == userId
                && x.Year == date.Year
            );

        if (leaveBalance == null)
        {
            throw new NotFoundException(
                ConfigItems.LeaveBalanceNotAvailable);
        }

        int remainingPaidLeave =
            leaveBalance.TotalPaidLeave -
            leaveBalance.UsedPaidLeave;

        if (remainingPaidLeave > 0)
        {
            leaveBalance.UsedPaidLeave += 1;
        }
        else
        {
            leaveBalance.UsedUnpaidLeave += 1;
        }

        _uow.LeaveBalances.Update(leaveBalance);
    }

}
