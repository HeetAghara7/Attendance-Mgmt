using System.Security.Claims;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface.DashBoardServiceInterface;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/employeedashboard")]
public class EmployeeDashBoardController : ControllerBase
{
    private readonly IEmployeeDashboardService _dashboardService;
    public EmployeeDashBoardController(IEmployeeDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }
    private int CurrentUserId
    {
        get
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }
    }
    [HttpGet("getsummarydata")]
    [Authorize(Roles = Roles.Employee)]
    public async Task<IActionResult> GetSummaryData()
    {
        EmployeeDashboardSummaryDto response = await _dashboardService.GetDashboardSummaryAsync(CurrentUserId);
        return Ok(ApiResponse<EmployeeDashboardSummaryDto>.SuccessResponse(response));
    }
    [HttpGet("getUpcomingholiday")]
    [Authorize(Roles = Roles.ManagerOrEmployee)]
    public async Task<IActionResult> GetUpcomingLeave()
    {
        List<EmployeeDashboardHolidayResponseDto> response = await _dashboardService.GetUpcomingHoliday();
        return Ok(ApiResponse<List<EmployeeDashboardHolidayResponseDto>>.SuccessResponse(response));
    }
    [HttpGet("getpichartdata")]
    [Authorize(Roles = Roles.Employee)]
    public async Task<IActionResult> GetPieChartData()
    {
        AttendancePieChartDto response = await _dashboardService.GetPieChartData(CurrentUserId);
        return Ok(ApiResponse<AttendancePieChartDto>.SuccessResponse(response));
    }
}
