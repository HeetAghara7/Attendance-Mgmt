using System.Security.Claims;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.SignalR;

namespace AttendanceMgmt.Application.NotificationService;

public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

        var userId = Context.User?
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (role == Roles.Manager.ToString())
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, Roles.Manager.ToString());
        }
        if(role == Roles.Employee.ToString())
        {
            await Groups.AddToGroupAsync(Context.ConnectionId , $"Employee_{userId}");
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

        if (role == Roles.Manager.ToString())
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, Roles.Manager.ToString());
        }
        await base.OnDisconnectedAsync(exception);
    }
}
