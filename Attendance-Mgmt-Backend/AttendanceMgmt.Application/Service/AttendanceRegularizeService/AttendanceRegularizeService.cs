using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Interface.AttedanceRegularizeREpositoryInterface;
using AttendanceMgmt.Application.NotificationService;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using AttendanceMgmt.Domain.Exceptions;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.SignalR;

namespace AttendanceMgmt.Application.Service.AttendanceRegularizeService;

public class AttendanceRegularizeService : IAttendanceRegularizeService
{
    private readonly IUnitOfWork _uow;
    private readonly IAttendanceRegularizeRepository _regularizeRepository;
    private readonly IHubContext<NotificationHub> _hubContext;

    public AttendanceRegularizeService(IUnitOfWork uow, IAttendanceRegularizeRepository regularizeRepository
    , IHubContext<NotificationHub> hubContext)
    {
        _uow = uow;
        _regularizeRepository = regularizeRepository;
        _hubContext = hubContext;
    }

    public async Task ApproveRequest(LeaveActionRequestdto request, int currentUserId)
    {
        AttendanceRegularize? regularize =
            await _uow.AttendanceRegularizes.FirstOrDefaultAsync(x => x.Id == request.Id);

        if (regularize == null)
        {
            throw new NotFoundException(ConfigItems.RegularizeRequestNotFound);
        }

        if (regularize.Status != RegularizationStatus.Pending)
        {
            throw new BadRequestException(ConfigItems.RegularixeRequestInvalidState);
        }

        Attendance attendance =
            await _uow.Attendances.FirstOrDefaultAsync(
                x => x.Id == regularize.AttendanceId)
            ?? throw new NotFoundException(ConfigItems.AttendanceNotFound);

        LeaveBalance leaveBalance =
            await _uow.LeaveBalances.FirstOrDefaultAsync(
                x => x.EmployeeId == regularize.EmployeeId &&
                     x.Year == attendance.Date.Year)
            ?? throw new NotFoundException(ConfigItems.LeaveBalanceNotAvailable);

        if (regularize.CurrentStatus == AttendanceStatus.Absent &&
            regularize.RequestedStatus == AttendanceStatus.Present)
        {
            if (leaveBalance.UsedUnpaidLeave > 0)
            {
                leaveBalance.UsedUnpaidLeave--;
            }
            else if (leaveBalance.UsedPaidLeave > 0)
            {
                leaveBalance.UsedPaidLeave--;
            }
        }

        if (regularize.CurrentStatus == AttendanceStatus.Present &&
            regularize.RequestedStatus == AttendanceStatus.Absent)
        {
            if (leaveBalance.TotalPaidLeave - leaveBalance.UsedPaidLeave > 0)
            {
                leaveBalance.UsedPaidLeave++;
            }
            else
            {
                leaveBalance.UsedUnpaidLeave++;
            }
        }

        attendance.Status =
            regularize.RequestedStatus ?? attendance.Status;

        attendance.AttendanceType =
            regularize.RequestedAttendanceType ?? attendance.AttendanceType;
        
        regularize.Status = RegularizationStatus.Approved;
        regularize.ActionBy = currentUserId;
        regularize.ActionAt = DateTime.UtcNow;
        regularize.ManagerRemark = request.ManagerComment;
        await _uow.SaveChangesAsync();
        await _hubContext.Clients
           .Group($"Employee_{regularize.EmployeeId}")
           .SendAsync(
               "ReceiveEmployeeNotification",
               new
               {
                   type = "Regularization_action",
                   leaveId = regularize.Id,
                   status = regularize.Status.ToString(),
                   message = $"Your regularize request was {regularize.Status}"
               }
           );
         
    }


    public async Task CancelRegularizeRequest(int id)
    {
        AttendanceRegularize? regularize = await _uow.AttendanceRegularizes.GetByIdAsync(id);
        if (regularize == null)
        {
            throw new NotFoundException(ConfigItems.RegularizeRequestNotFound);
        }
        if (regularize.Status != RegularizationStatus.Pending)
        {
            throw new BadRequestException(ConfigItems.RegularixeRequestInvalidState);
        }
        regularize.Status = RegularizationStatus.Cancelled;
        _uow.AttendanceRegularizes.Update(regularize);
        await _uow.SaveChangesAsync();
    }


    public async Task CreateAattendanceRequest(AttendaceRegularizeRequestDto request, int currentUserId)
    {
        bool isEmployee = await _uow.Users.ExistsAsync(x => x.Id == currentUserId);
        if (!isEmployee)
        {
            throw new NotFoundException(ConfigItems.Usernotfound);
        }
        Attendance? attendance = await _uow.Attendances.FirstOrDefaultAsync(x => x.Id == request.AttendanceId);
        if (attendance == null)
        {
            throw new NotFoundException(ConfigItems.AttendanceNotFound);
        }
        bool isAttendanceRegularize = await _uow.AttendanceRegularizes.ExistsAsync(x =>
         x.AttendanceId == request.AttendanceId &&
         x.Status != RegularizationStatus.Rejected);
        if (isAttendanceRegularize)
        {
            throw new NotFoundException(ConfigItems.AttendanceRequestAvailable);
        }

        if (attendance?.AttendanceType == request.RequestedType &&
            attendance?.Status == request.RequestedStatus)
        {
            throw new BadRequestException(ConfigItems.AttendanceRegularizeSameREquest);
        }

        AttendanceRegularize attendanceRegularize = new AttendanceRegularize
        {
            EmployeeId = currentUserId,
            AttendanceId = request.AttendanceId,
            RequestedAt = DateTime.UtcNow,
            RequestedStatus = request.RequestedStatus,
            RequestedAttendanceType = request.RequestedType,
            CurrentStatus = request.PrviousStatus,
            CurrentAttendanceType = request.PreviousType,
            Reason = request.Reason!,
            Status = RegularizationStatus.Pending
        };
        await _uow.AttendanceRegularizes.AddAsync(attendanceRegularize);
        await _uow.SaveChangesAsync();
        await _hubContext.Clients.Group(Roles.Manager.ToString()).SendAsync(
            "ReceiveLeaveEvent",
            new
            {
                type = "New_Regularize",
                leaveId = attendanceRegularize.Id,
                employeeName = attendanceRegularize.Employee?.Name,
                message = $"{attendanceRegularize.Employee?.Name} applied for Attendance Regularize"
            }
        );

    }

    public async Task<AttendaceRegularizePagedDto> GetAllRegularizedRequest(AttendanceRegularizeGridRequestDto request)
    {
        int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
        int skip = (request.PageNumber > 1 ? request.PageNumber - 1 : 0) * pageSize;

        (List<AttendanceRegularize> regularizes, int totalCount) = await _regularizeRepository
                            .GetAllRegularizedRequest(pageSize, skip, request?.status, request?.Search!);

        List<AttendaceRegularizeGridDto> data = regularizes.Select(x => new AttendaceRegularizeGridDto
        {
            Id = x.Id,
            Name = x.Employee.Name,
            Reason=x.Reason,
            Date=x.Attendance.Date,
            CurrentStatus = x.Attendance.Status.ToString(),
            CuurentType = x.Attendance.AttendanceType.ToString()!,
            RequestedStatus = x.RequestedStatus.ToString(),
            RequestedType = x.RequestedAttendanceType.ToString(),
            Status = x.Status.ToString()
        }).ToList();

        AttendaceRegularizePagedDto response = new AttendaceRegularizePagedDto
        {
            Data = data,
            Record = totalCount
        };
        return response;
    }


    public async Task<AttendaceRegularizePagedDto> GetAttendanceRegularizeGrid(AttendanceRegularizeGridRequestDto request, int currentUserId)
    {
        int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
        int skip = (request.PageNumber > 1 ? request.PageNumber - 1 : 0) * pageSize;
        (List<AttendanceRegularize> regularizes, int totalCount) = await _regularizeRepository
                            .GetEmployeeAttendanceRegularizeRequest(currentUserId, pageSize, skip, request?.status);

        List<AttendaceRegularizeGridDto> data = regularizes.Select(x => new AttendaceRegularizeGridDto
        {
            Id = x.Id,
            Reason=x.Reason,
            Date=x.Attendance.Date,
            CurrentStatus = x.Attendance.Status.ToString(),
            CuurentType = x.Attendance.AttendanceType.ToString()!,
            RequestedStatus = x.RequestedStatus.ToString(),
            RequestedType = x.RequestedAttendanceType.ToString(),
            Status = x.Status.ToString()
        }).ToList();

        AttendaceRegularizePagedDto response = new AttendaceRegularizePagedDto
        {
            Data = data,
            Record = totalCount
        };
        return response;
    }

    public async Task RejectLeave(LeaveActionRequestdto request, int currentUserId)
    {
        AttendanceRegularize? regularize = await _uow.AttendanceRegularizes.GetByIdAsync(request.Id);
        if (regularize == null)
        {
            throw new NotFoundException(ConfigItems.RegularizeRequestNotFound);
        }
        if (regularize.Status != RegularizationStatus.Pending)
        {
            throw new BadRequestException(ConfigItems.RegularixeRequestInvalidState);
        }
        regularize.Status = RegularizationStatus.Rejected;
        regularize.ActionBy = currentUserId;
        regularize.ActionAt = DateTime.UtcNow;
        regularize.ManagerRemark = request.ManagerComment;
        _uow.AttendanceRegularizes.Update(regularize);
        await _uow.SaveChangesAsync();
         await _hubContext.Clients
           .Group($"Employee_{regularize.EmployeeId}")
           .SendAsync(
               "ReceiveEmployeeNotification",
               new
               {
                   type = "Regularization_action",
                   leaveId = regularize.Id,
                   status = regularize.Status.ToString(),
                   message = $"Your regularize request was {regularize.Status}"
               }
           );
    }

}
