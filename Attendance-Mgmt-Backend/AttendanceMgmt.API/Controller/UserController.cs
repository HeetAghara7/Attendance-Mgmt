using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Domain.StaticClass;
using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Domain.ConfigItems;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    public UserController(IUserService userService)
    {
        _userService = userService;
    }
    private int CurrentUserId
    {
        get
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }
    }
    [HttpPost("create")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> CreateUser([FromBody] UserRequestDto request)
    {
        ApiResponse<string> response = await _userService.CreateUserAsync(request, CurrentUserId);
        return StatusCode(response.StatusCode, response);
    }
    [HttpGet("getprofile")]
    [Authorize(Roles = Roles.ManagerOrEmployee)]
    public async Task<IActionResult> GetProfileDetails()
    {
        ApiResponse<UserProfileDto> result = await _userService.GetProfileAsync(CurrentUserId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("getusergrid")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> GetUserGrid([FromBody] UserGridRequestDto request)
    {
        UserPagedResponseDto response = await _userService.GetUserGridAsync(request);
        return Ok(response);
    }
    [HttpDelete("deleteemployee/{id}")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        bool result = await _userService.DeleteEmployee(id, CurrentUserId);
        if (result)
        {
            return Ok(ApiResponse<string>.SuccessResponse(null!, ConfigItems.EmployeeDelete, 200));
        }
        return BadRequest(
        ApiResponse<string>.FailureResponse(
            ConfigItems.FailedToDelete,
            400
        )
    );
    }

}
