using System.Security.Claims;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/leavebalance")]
public class LeaveBalanceController : ControllerBase
{
    private readonly ILeaveBalanceService _leaveBalanceService;
    public LeaveBalanceController(ILeaveBalanceService leaveBalanceService)
    {
        _leaveBalanceService = leaveBalanceService; 
    }
    private int CurrentUserId
    {
        get
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }
    }

    [HttpGet("employeeleavebalance")]
    [Authorize(Roles=Roles.Manager)]
    [EnableRateLimiting("sliding")]
    public async Task<IActionResult> GetLeaveBalance([FromQuery]LeaveBalanceRequestDto request)
    {
       LeaveBalanceResponseDto response = await _leaveBalanceService.GetLeaveBalance(request);
       return Ok(ApiResponse<LeaveBalanceResponseDto>.SuccessResponse(response));
    }
    [HttpGet("getemployee")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> GetEmployeeList()
    {
        List<EmployeeResponseDto> response =await _leaveBalanceService.GetEmployee();
        return Ok(ApiResponse<List<EmployeeResponseDto>>.SuccessResponse(response));
    }
    [HttpGet("getleavebalance")]
    [Authorize(Roles = Roles.Employee)]
    public async Task<IActionResult> GetLeaveBalance()
    {
        List<LeaveBalanceResponse> response = await _leaveBalanceService.GetLeaveBalance(CurrentUserId);
        return Ok(ApiResponse<List<LeaveBalanceResponse>>.SuccessResponse(response));
    }
}
