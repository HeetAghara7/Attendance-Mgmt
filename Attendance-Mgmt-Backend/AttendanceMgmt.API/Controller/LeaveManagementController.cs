using System.Security.Claims;
using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface.LeaveServiceInterface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/leave")]
public class LeaveManagementController : ControllerBase
{
    private readonly ILeaveService _leaveService;
    private readonly ILeaveApproveService _approveService;
    public LeaveManagementController(ILeaveService leaveService , ILeaveApproveService approveService)
    {
        _leaveService = leaveService ;
        _approveService = approveService;
    }
    private int CurrentUserId
    {
        get
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }
    }

    [HttpPost("leaverequest")]
    [Authorize(Roles = Roles.Employee)]
    public async Task<IActionResult> LeaveRequest([FromBody] LeaveRequestDto request)
    {
        await _leaveService.LeaveRequest(request , CurrentUserId);
        return Ok(ApiResponse<string>.SuccessResponse(null!,ConfigItems.LeaveRequestSubmitted));
    }
    [HttpPost("getleavegrid")]
    [Authorize(Roles = Roles.Employee)]
    public async Task<IActionResult> GetLeaveGerid([FromBody]LeaveGridRequestDto request)
    {
        LeavePagedResponseDto response = await _leaveService.GetLeaveGrid(request,CurrentUserId);
        return Ok(ApiResponse<LeavePagedResponseDto>.SuccessResponse(response));
    }
    [HttpPost("getmanagerleaverequest")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> GetLeaveRequestgrid([FromBody]LeaveGridRequestDto request)
    {
        ManagerLeaveRequestPagedDto response = await _leaveService.GetLeaveRequest(request);
        return Ok(ApiResponse<ManagerLeaveRequestPagedDto>.SuccessResponse(response));
    }
    [HttpPut("rejectleaverequest")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> RejectLeaveRequest([FromBody] LeaveActionRequestdto request)
    {
        await _leaveService.RejectLeaveRequest(request,CurrentUserId);
        return Ok(ApiResponse<string>.SuccessResponse(null!,ConfigItems.LeaveRejected));
    }
    [HttpPut("approveleaverequest")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> ApproveLeaveRequest([FromBody] LeaveActionRequestdto request)
    {
        await _approveService.ApproveLeaveRequest(request , CurrentUserId);
        return Ok(ApiResponse<string>.SuccessResponse(null!,ConfigItems.LeaveApproved));
    }
    [HttpPatch("leaveCancel/{id}")]
    [Authorize(Roles=Roles.Employee)]
    public async Task<IActionResult> CancelLeave(int id)
    {
        await _leaveService.CancelLeave(id);
        return Ok(ApiResponse<string>.SuccessResponse(null!,ConfigItems.LeaveCancelled));
    }
    
}
