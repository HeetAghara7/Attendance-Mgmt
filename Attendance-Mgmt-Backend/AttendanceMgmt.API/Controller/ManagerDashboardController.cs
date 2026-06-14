using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface.DashBoardServiceInterface;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/managerdashboard")]
[Authorize(Roles = Roles.Manager)]
public class ManagerDashboardController : ControllerBase
{
    private readonly IManagerDashboardService _dashboardService;
    public ManagerDashboardController(IManagerDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }
    [HttpGet("getweeklyattendance")]
    public async Task<IActionResult> GetWeeklyAttendance()
    {
        List<WeeklyAttendanceChartDto> response = await _dashboardService.GetWeeklyAttendanceData();
        return Ok(ApiResponse<List<WeeklyAttendanceChartDto>>.SuccessResponse(response));
    }
    [HttpGet("gethighestleave")]
    public async Task<IActionResult> GetHighestLeave()
    {
        List<HighestLeaveEmployeeResponse> response = await _dashboardService.GetEmployeeWithHighestLeave();
        return Ok(ApiResponse<List<HighestLeaveEmployeeResponse>>.SuccessResponse(response));
    }
    [HttpGet("getpendingleave")]
    public async Task<IActionResult> GetPendingLeaveRequest()
    {
        List<PendingLeaveResponseDto> response = await _dashboardService.GetPendingLeaveRequest();
        return Ok(ApiResponse<List<PendingLeaveResponseDto>>.SuccessResponse(response));
    }
}
