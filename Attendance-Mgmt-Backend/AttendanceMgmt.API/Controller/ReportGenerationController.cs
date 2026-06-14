using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.Interface.ReportServiceInterface;
using AttendanceMgmt.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/reportgeneration")]
public class ReportGenerationController : ControllerBase
{
    private readonly IReportService _reportService ;
    public ReportGenerationController(IReportService reportService)
    {
        _reportService = reportService;
    }
    [HttpPost("generate-report")]
    public async Task<IActionResult> GenerateReport(ReportGenerationRequestDto request)
    {
        var fileBytes =
            await _reportService.GenerateReportAsync(request);

        string fileName =
            request.Type == ReportType.AttendanceReport
            ? "AttendanceSummary.csv"
            : "LeaveBalance.csv";

        return File(
            fileBytes,
            "text/csv",
            fileName);
    }
}
