using System.Text;
using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.Interface.ReportGenerationRepositoryInterface;
using AttendanceMgmt.Application.Interface.ReportServiceInterface;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using AttendanceMgmt.Domain.Exceptions;

namespace AttendanceMgmt.Application.Service;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;
    public ReportService(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }
    public Task<byte[]> GenerateReportAsync(ReportGenerationRequestDto request)
    {

        return request.Type switch
        {
            ReportType.AttendanceReport => GenerateAttendanceSummaryReport(request),

            ReportType.LeaveBalanceReport => GenerateLeaveBalanceReport(request),

            _ => throw new BadRequestException("")
        };
    }
    private async Task<byte[]> GenerateAttendanceSummaryReport(ReportGenerationRequestDto request)
    {
        List<Attendance> attendances =
            await _reportRepository
                .GetAttendanceByYearAsync(request.Year,request.Month);

        var groupedData = attendances
            .GroupBy(x => new
            {
                x.EmployeeId,
                x.Employee.Name
            })
            .Select(x => new
            {
                EmployeeId = x.Key.EmployeeId,

                EmployeeName = x.Key.Name,

                PresentDays = x.Count(a =>
                    a.Status == AttendanceStatus.Present),

                AbsentDays = x.Count(a =>
                    a.Status == AttendanceStatus.Absent),

                HalfDays = x.Count(a =>
                    a.Status == AttendanceStatus.FirstHalf ||
                    a.Status == AttendanceStatus.SecondHalf)
            })
            .ToList();

        var builder = new StringBuilder();

        builder.AppendLine(
            "EmployeeId,EmployeeName,PresentDays,AbsentDays,HalfDays");

        foreach (var item in groupedData)
        {
            builder.AppendLine(
                $"{item.EmployeeId}," +
                $"{item.EmployeeName}," +
                $"{item.PresentDays}," +
                $"{item.AbsentDays}," +
                $"{item.HalfDays}");
        }

        return Encoding.UTF8.GetBytes(builder.ToString());
    }
    private async Task<byte[]> GenerateLeaveBalanceReport(ReportGenerationRequestDto request)
    {
        List<LeaveBalance> leaveBalances =
            await _reportRepository.GetLeaveBalanceByYearAsync(request.Year,request.Month);

        var builder = new StringBuilder();

        builder.AppendLine(
            "EmployeeId,EmployeeName,AllocatedPaidLeave," +
            "CarryForwardPaidLeave,TotalPaidLeave," +
            "UsedPaidLeave,UsedUnpaidLeave,RemainingLeave");

        foreach (LeaveBalance item in leaveBalances)
        {
            int remainingLeave =
                item.TotalPaidLeave - item.UsedPaidLeave;

            builder.AppendLine(
                $"{item.EmployeeId}," +
                $"{item.User.Name}," +
                $"{item.AllocatedPaidLeave}," +
                $"{item.CarryForwardPaidLeave}," +
                $"{item.TotalPaidLeave}," +
                $"{item.UsedPaidLeave}," +
                $"{item.UsedUnpaidLeave}," +
                $"{remainingLeave}");
        }

        return Encoding.UTF8.GetBytes(builder.ToString());
    }
}
