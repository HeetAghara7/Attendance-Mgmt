using System.Security.Claims;
using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface.PublicHolidayServiceInterface;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMgmt.API.Controller;

[ApiController]
[Route("api/publicholiday")]
[Authorize(Roles = Roles.Manager)]
public class PublicholidayController : ControllerBase
{
    private readonly IPublicHolidayService _holidayService;
    public PublicholidayController(IPublicHolidayService holidayService)
    {
        _holidayService = holidayService;
    }
    private int CurrentUserId
    {
        get
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }
    }

    [HttpPost("addholiday")]
    public async Task<IActionResult> AddHoliday(PublicHolidayRequestDto request)
    {
        string result = await _holidayService.AddPublicHoliday(request, CurrentUserId);
        return Ok(ApiResponse<string>.SuccessResponse(null!,result));
    }
    [HttpDelete("removeholiday/{id}")]
    public async Task<IActionResult> RemoveHoliday(int id)
    {
        bool isDelete = await _holidayService.RemoveHoliday(id);
        return isDelete
            ? Ok(ApiResponse<string>.SuccessResponse(null!,"Deleted Successfully"))
            : BadRequest(ApiResponse<string>.FailureResponse("Delete Failed"));
    }
    [HttpGet("getholiday/{year}")]
    public async Task<IActionResult> GetHoliday(int year)
    {
        List<HolidayResponseDto> holidays =
            await _holidayService.GetHoliday(year);

        return Ok(ApiResponse<List<HolidayResponseDto>>.SuccessResponse(holidays));
    }
}
