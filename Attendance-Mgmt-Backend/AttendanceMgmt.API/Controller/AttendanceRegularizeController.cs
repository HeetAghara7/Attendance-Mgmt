using System.Security.Claims;
using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/attendanceregularize")]
public class AttendanceRegularizeController : ControllerBase
{
    private readonly IAttendanceRegularizeService _regularizeService;
    public AttendanceRegularizeController(IAttendanceRegularizeService regularizeService)
    {
        _regularizeService = regularizeService;
    }
    private int CurrentUserId
    {
        get
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }
    }

    [HttpPost("applyregularize")]
    [Authorize(Roles = Roles.Employee)]
    public async Task<IActionResult> ApplyRegularizeReduest(AttendaceRegularizeRequestDto request)
    {
        await _regularizeService.CreateAattendanceRequest(request, CurrentUserId);
        return Ok(ApiResponse<string>.SuccessResponse(null!,ConfigItems.AttendanceRegularizeApplied));
    }
    [HttpPost("getemployeeattendanceregularizegrid")]
    [Authorize(Roles = Roles.Employee)]
    public async Task<IActionResult> GetAttendanceRegularizeGridForEmployee(AttendanceRegularizeGridRequestDto request)
    {
        AttendaceRegularizePagedDto response =await _regularizeService.GetAttendanceRegularizeGrid(request , CurrentUserId);
        return Ok(ApiResponse<AttendaceRegularizePagedDto>.SuccessResponse(response));
    }
    [HttpPost("getallregularizerequest")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult>GetAllRegularizeRequest(AttendanceRegularizeGridRequestDto request)
    {
        AttendaceRegularizePagedDto response = await _regularizeService.GetAllRegularizedRequest(request);
        return Ok(ApiResponse<AttendaceRegularizePagedDto>.SuccessResponse(response));
    }
    [HttpPut("cancelregularizerequest/{id}")]
    [Authorize(Roles = Roles.Employee)]
    public async Task<IActionResult> CancelRequest(int id)
    {
        await _regularizeService.CancelRegularizeRequest(id);
        return Ok(ApiResponse<string>.SuccessResponse(null!,ConfigItems.CencelRegularizeRequest));
    }
    [HttpPut("rejectregularizerequest")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> RejectRequest(LeaveActionRequestdto request)
    {
        await _regularizeService.RejectLeave(request,CurrentUserId);
        return Ok(ApiResponse<string>.SuccessResponse(null!,ConfigItems.RejectRegularizeRequest));
    }
    [HttpPut("approveregularizerequest")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> ApproveRequest(LeaveActionRequestdto request)
    {
        await _regularizeService.ApproveRequest(request,CurrentUserId);
        return Ok(ApiResponse<string>.SuccessResponse(null!,ConfigItems.ApproveRegularizeRequest));
    }
}
