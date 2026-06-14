using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Interface.LeaveServiceInterface;
using AttendanceMgmt.Application.NotificationService;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using AttendanceMgmt.Domain.Exceptions;
using AttendanceMgmt.Domain.Static;
using Microsoft.AspNetCore.SignalR;

namespace AttendanceMgmt.Application.Service.LeaveService;

public class LeaveApproveService : ILeaveApproveService
{
    private readonly IUnitOfWork _uow;
    private readonly IHubContext<NotificationHub> _hubContext;
    public LeaveApproveService(IUnitOfWork uow , IHubContext<NotificationHub> hubContext)
    {
        _uow = uow;
        _hubContext = hubContext;
    }
    public async Task ApproveLeaveRequest(LeaveActionRequestdto request, int currentUserId)
    {
        Leave? leave = await _uow.Leaves.GetByIdAsync(request.Id);

        if (leave == null)
            throw new NotFoundException(ConfigItems.LeaveRequestNotFound);

        if (leave.Status != LeaveStatus.Pending)
            throw new BadRequestException(ConfigItems.LeaveProcessed);

        Dictionary<int, int> yearlyLeaves = SplitLeaveYearWise(leave);

        foreach (var item in yearlyLeaves)
        {
            int year = item.Key;
            int requestedDays = item.Value;

            LeaveBalance balance =
                await CreateLeaveBalanceIfNotExists(
                    leave.EmployeeId,
                    year);

            UpdateLeaveBalance(balance, requestedDays);
        }

        leave.Status = LeaveStatus.Approved;
        leave.ManagerComment = request.ManagerComment?.Trim();
        leave.ApprovedBy = currentUserId;
        leave.ModifyAt = DateTime.UtcNow;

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
    private Dictionary<int, int> SplitLeaveYearWise(Leave leave)
    {
        Dictionary<int, int> result = new();

        for (DateOnly date = leave.StartDate;
             date <= leave.EndDate;
             date = date.AddDays(1))
        {
            if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                continue;

            int year = date.Year;

            if (!result.ContainsKey(year))
                result[year] = 0;

            result[year]++;
        }

        return result;
    }
    private async Task<LeaveBalance> CreateLeaveBalanceIfNotExists(int employeeId, int year)
    {
        LeaveBalance? balance =
            await _uow.LeaveBalances.FirstOrDefaultAsync(x =>
                x.EmployeeId == employeeId &&
                x.Year == year);

        if (balance != null)
            return balance;

        LeaveBalance? previous = await _uow.LeaveBalances.FirstOrDefaultAsync(x =>
            x.EmployeeId == employeeId &&
            x.Year == year - 1);

        int carryForward = 0;

        if (previous != null)
        {
            carryForward =
                previous.TotalPaidLeave - previous.UsedPaidLeave;

            carryForward = Math.Max(carryForward, 0);
        }

        balance = new LeaveBalance
        {
            EmployeeId = employeeId,
            Year = year,
            AllocatedPaidLeave = DefaultLeave.DefaultPaidLeave,
            CarryForwardPaidLeave = carryForward,
            UsedPaidLeave = 0,
            UsedUnpaidLeave = 0,
            TotalPaidLeave = DefaultLeave.DefaultPaidLeave + carryForward
        };

        await _uow.LeaveBalances.AddAsync(balance);

        return balance;
    }
    private static void UpdateLeaveBalance(LeaveBalance balance, int requestedDays)
    {
        int available = balance.TotalPaidLeave - balance.UsedPaidLeave;

        if (available >= requestedDays)
        {
            balance.UsedPaidLeave += requestedDays;
        }
        else
        {
            if (available > 0)
                balance.UsedPaidLeave += available;

            balance.UsedUnpaidLeave += requestedDays - Math.Max(available, 0);
        }
    }

}