using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface.IAuthServiceInterface;
using AttendanceMgmt.Domain.ConfigItems;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/auth")]
public class Authcontroller : ControllerBase
{
    private readonly IAuthService _authservice;
    public Authcontroller(IAuthService authService)
    {
        _authservice = authService;
    }
    [HttpPost("login")]
    [EnableRateLimiting("sliding")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
    {
        LoginResponseDto result = await _authservice.LoginAsync(request);
        return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result, ConfigItems.LoginSuccess));
    }
}
