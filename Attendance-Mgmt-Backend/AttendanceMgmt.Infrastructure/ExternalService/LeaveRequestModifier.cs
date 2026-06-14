using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AttendanceMgmt.Infrastructure.ExternalService;

public class LeaveRequestModifier : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly TimeSpan _checkInterval = TimeSpan.FromDays(1);
    private readonly ILogger<LeaveRequestModifier> _logger;

    public LeaveRequestModifier(IServiceProvider serviceProvider, ILogger<LeaveRequestModifier> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessLeaveRequest();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Leave request Worker");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }
    private async Task ProcessLeaveRequest()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        List<Leave> leaves = await context.Leaves
                .Where(x=>x.StartDate <= DateOnly.FromDateTime(DateTime.Today)).ToListAsync();
        
        foreach(Leave leave in leaves)
        {
            leave.Status = LeaveStatus.NotAnswered;
        }
        await context.SaveChangesAsync();
    }

}
