using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Interface.LeaveRepositoryInterface;
using AttendanceMgmt.Application.Interface.LeaveServiceInterface;
using AttendanceMgmt.Application.NotificationService;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using AttendanceMgmt.Domain.Exceptions;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.SignalR;

namespace AttendanceMgmt.Application.Service.LeaveService;

public class LeaveService : ILeaveService
{
    private readonly IUnitOfWork _uow;
    private readonly ILeaveRepository _leaveRepository;
    private readonly IHubContext<NotificationHub> _hubContext;

    public LeaveService(IUnitOfWork uow, ILeaveRepository leaveRepository,
            IHubContext<NotificationHub> hubContext)
    {
        _uow = uow;
        _leaveRepository = leaveRepository;
        _hubContext = hubContext;
    }
    public async Task LeaveRequest(LeaveRequestDto request, int currentUserId)
    {
        if (request.StartDate > request.EndDate)
        {
            throw new BadRequestException(ConfigItems.InvalidLeaveDate);
        }
        bool isConflict =
            await _uow.Leaves.ExistsAsync(x => x.EmployeeId == currentUserId &&
             (x.Status == LeaveStatus.Approved || x.Status == LeaveStatus.Pending) && request.StartDate <= x.EndDate
             && request.EndDate >= x.StartDate
            );
        if (isConflict)
        {
            throw new ConflictException(ConfigItems.ConflictLeaveDate);
        }
        int totalDays = 0;
        for (DateOnly date = request.StartDate; date <= request.EndDate; date = date.AddDays(1))
        {
            bool isWeekend =
                date.DayOfWeek == DayOfWeek.Saturday ||
                date.DayOfWeek == DayOfWeek.Sunday;

            bool isHoliday =
                await _uow.PublicHolidays.ExistsAsync(x =>
                    x.Date == date);

            if (isWeekend || isHoliday)
            {
                continue;
            }
            totalDays++;
        }
        if (totalDays <= 0)
        {
            throw new BadRequestException(ConfigItems.ContainOnlyWeekend);
        }
        bool attendanceexits = await _uow.Attendances.ExistsAsync(x => x.Date == request.StartDate);
        if (attendanceexits)
        {
            throw new ConflictException(ConfigItems.AttendanceAvailable);
        }
        Leave leave = new Leave
        {
            EmployeeId = currentUserId,
            Reason = request.Reason.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            CreatedAt = DateTime.UtcNow,
            Status = LeaveStatus.Pending,
            TotalDays = totalDays,
            Type = request.LeaveType
        };
        await _uow.Leaves.AddAsync(leave);
        await _uow.SaveChangesAsync();
        User? user = await _uow.Users.GetByIdAsync(currentUserId);
        await _hubContext.Clients.Group(Roles.Manager.ToString()).SendAsync(
            "ReceiveLeaveEvent",
            new
            {
                type = "NEW_LEAVE_REQUEST",
                leaveId = leave.Id,
                employeeName = user?.Name,
                message = $"{user?.Name} applied for leave"
            }
        );
    }

    public async Task<LeavePagedResponseDto> GetLeaveGrid(LeaveGridRequestDto request, int currentUserId)
    {
        int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
        int skip = (request.PageNumber > 1 ? request.PageNumber - 1 : 0) * pageSize;

        (List<Leave> Leave, int totalCount) = await _leaveRepository.GetLeaveAsync(request.Month,
                                                request.Year, request.Status, skip, pageSize, currentUserId);

        List<LeaveGridResponseDto> data = Leave.Select(l => new LeaveGridResponseDto
        {
            Id = l.Id,
            Reason = l.Reason,
            StartDate = l.StartDate,
            EndDate = l.EndDate,
            TotalDays = l.TotalDays,
            Status = l.Status.ToString(),
            Type = l.Type.ToString()
        }).ToList();

        return new LeavePagedResponseDto
        {
            Data = data,
            TotalRecords = totalCount
        };

    }

    public async Task<ManagerLeaveRequestPagedDto> GetLeaveRequest(LeaveGridRequestDto request)
    {
        int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
        int skip = (request.PageNumber > 1 ? request.PageNumber - 1 : 0) * pageSize;
        (List<Leave> Leave, int totalCount) = await _leaveRepository.GetLeaveRequest(request.Month,
                                    request.Year, skip, pageSize, request.Search, request.Status);

        List<ManagerLeaveRequestGrid> data = Leave.Select(l => new ManagerLeaveRequestGrid
        {
            id = l.Id,
            EmployeeId = l.EmployeeId,
            Name = l.User.Name,
            Reason = l.Reason,
            StartDate = l.StartDate,
            EndDate = l.EndDate,
            TotalDay = l.TotalDays,
            LeaveStatus = l.Status.ToString(),
            LeaveType = l.Type.ToString()
        }).ToList();

        return new ManagerLeaveRequestPagedDto
        {
            TotalRecored = totalCount,
            Data = data
        };
    }

    public async Task RejectLeaveRequest(LeaveActionRequestdto request, int currentUserId)
    {
        Leave? leave = await _uow.Leaves.GetByIdAsync(request.Id);

        if (leave == null)
        {
            throw new NotFoundException(ConfigItems.LeaveRequestNotFound);
        }
        if (leave.Status != LeaveStatus.Pending)
        {
            throw new BadRequestException(ConfigItems.LeaveProcessed);
        }
        leave.Status = LeaveStatus.Rejected;
        leave.ModifyAt = DateTime.UtcNow;
        leave.ApprovedBy = currentUserId;
        leave.ManagerComment = request.ManagerComment;
        _uow.Leaves.Update(leave);
        await _uow.SaveChangesAsync();

        await _hubContext.Clients
            .Group($"Employee_{leave.EmployeeId}")
            .SendAsync(
                "ReceiveEmployeeNotification",
                new
                {
                    type = "LEAVE_STATUS",
                    leaveId = leave.Id,
                    status = leave.Status.ToString(),
                    message = $"Your leave request was {leave.Status}"
                }
            );
    }
    public async Task CancelLeave(int id)
    {
        Leave? leave = await _uow.Leaves.GetByIdAsync(id);
        LeaveBalance? balance = await _uow.LeaveBalances.FirstOrDefaultAsync(
                                    c=>c.EmployeeId == leave!.EmployeeId 
                                    && c.Year == DateTime.Today.Year);
        if (leave == null)
        {
            throw new NotFoundException(ConfigItems.LeaveRequestNotFound);
        }
        if (leave.Status != LeaveStatus.Pending && leave.Status != LeaveStatus.Approved)
        {
            throw new BadRequestException(ConfigItems.LeaveInvalidState);
        }
        if(leave.StartDate > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new BadRequestException(ConfigItems.LeaveStarted);
        }
        if(balance!=null && leave.Status ==LeaveStatus.Approved)
        {
            balance.UsedPaidLeave = balance.UsedPaidLeave - leave.TotalDays;
            _uow.LeaveBalances.Update(balance);
        }
        leave.Status = LeaveStatus.Cancelled;
        leave.ModifyAt = DateTime.UtcNow;
        _uow.Leaves.Update(leave);
        await _uow.SaveChangesAsync();
    }
}
