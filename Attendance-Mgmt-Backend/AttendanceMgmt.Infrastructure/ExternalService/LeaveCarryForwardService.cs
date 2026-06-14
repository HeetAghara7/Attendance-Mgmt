using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Static;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AttendanceMgmt.Infrastructure.ExternalService;

public class LeaveCarryForwardService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<LeaveCarryForwardService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromDays(1);

    public LeaveCarryForwardService(
        IServiceProvider serviceProvider,
        ILogger<LeaveCarryForwardService> logger)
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
                await ProcessYearlyBalance();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Leave Balance Worker");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    private async Task ProcessYearlyBalance()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        int currentYear = DateTime.UtcNow.Year;
        int previousYear = currentYear - 1;

        List<LeaveBalance> previousBalances = await context.LeaveBalances
            .Where(x => x.Year == previousYear)
            .ToListAsync();

        foreach (LeaveBalance oldBalance in previousBalances)
        {
            bool existsCurrentYear = await context.LeaveBalances.AnyAsync(x =>
                x.EmployeeId == oldBalance.EmployeeId &&
                x.Year == currentYear);

            if (existsCurrentYear)
                continue;

            int remaining = oldBalance.TotalPaidLeave - oldBalance.UsedPaidLeave;
            remaining = Math.Max(remaining, 0);

            LeaveBalance newBalance = new LeaveBalance
            {
                EmployeeId = oldBalance.EmployeeId,
                Year = currentYear,
                AllocatedPaidLeave = DefaultLeave.DefaultPaidLeave,
                CarryForwardPaidLeave = remaining,
                UsedPaidLeave = 0,
                UsedUnpaidLeave = 0,
                TotalPaidLeave = DefaultLeave.DefaultPaidLeave + remaining
            };

            await context.LeaveBalances.AddAsync(newBalance);
        }

        await context.SaveChangesAsync();
    }
}
