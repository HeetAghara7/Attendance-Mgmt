namespace AttendanceMgmt.Infrastructure.ExternalService;
using System.Threading;
using System.Threading.Tasks;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
public class AttendanceFillingService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AttendanceFillingService> _logger;

    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(12);

    public AttendanceFillingService(
        IServiceProvider serviceProvider,
        ILogger<AttendanceFillingService> logger)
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
                await FillAbsentAttendance();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Attendance Worker");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    private async Task FillAbsentAttendance()
    {
        using var scope = _serviceProvider.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        DateOnly yesterday =
            DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

        if (yesterday.DayOfWeek == DayOfWeek.Saturday ||
            yesterday.DayOfWeek == DayOfWeek.Sunday)
        {
            return;
        }

        bool isHoliday = await context.PublicHolidays
            .AnyAsync(x => x.Date == yesterday);

        if (isHoliday)
        {
            return;
        }

        var employees = await context.Users
            .Where(x =>
                x.IsActive &&
                x.Role == UserRole.Employe)
            .ToListAsync();

        if (!employees.Any())
        {
            return;
        }

        var existingAttendanceUserIds =
            await context.Attendances
                .Where(x => x.Date == yesterday)
                .Select(x => x.EmployeeId)
                .ToListAsync();

        var absentEmployees = employees
            .Where(x =>
                !existingAttendanceUserIds.Contains(x.Id))
            .ToList();

        List<Attendance> attendances = [];

        foreach (var employee in absentEmployees)
        {
            attendances.Add(new Attendance
            {
                EmployeeId = employee.Id,
                Date = yesterday,
                Status = AttendanceStatus.Absent,
                CreatedAt = DateTime.UtcNow
            });
        }

        await context.Attendances.AddRangeAsync(attendances);
        await context.SaveChangesAsync();
    }

}
