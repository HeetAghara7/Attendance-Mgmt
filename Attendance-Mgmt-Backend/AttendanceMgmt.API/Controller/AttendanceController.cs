

using System.Security.Claims;
using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface.AttendanceServiceInterface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.StaticClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMgmt.API.Controller
{
    [Route("api/attendance")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IEmployeeAttendance _employeeAttendance;
        private readonly IFillAttendanceService _fillAttendanceService;
        public AttendanceController(IAttendanceService attendanceService , IEmployeeAttendance employeeAttendance
        ,IFillAttendanceService fillAttendanceService)
        {
            _attendanceService = attendanceService;
            _employeeAttendance = employeeAttendance;
            _fillAttendanceService=fillAttendanceService;
        }
        private int CurrentUserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                return claim != null ? int.Parse(claim.Value) : 0;
            }
        }
        [HttpPost("getattendance")]
         [Authorize(Roles = Roles.Employee)]
        public async Task<IActionResult> GetAttendance(AttendanceRequestDto requestDto)
        {
            MonthlyAttendanceResponseDto result = await _attendanceService.GetEmployeeAttendance(requestDto.Month,requestDto.Year,CurrentUserId);
            return Ok( ApiResponse<MonthlyAttendanceResponseDto>.SuccessResponse(result, ConfigItems.AttendanceFetched));

        }
        [HttpPost("fillattendance")]
        [Authorize(Roles = Roles.Employee)]
        public async Task<IActionResult> FillAttendance(FillAttendanceRequestDto request)
        {
            bool result = await _fillAttendanceService.FillAttendance(request, CurrentUserId);
            if (result)
            {
                return Ok(ApiResponse<string>.SuccessResponse(null!, ConfigItems.AttendanceFilled, 200));
            }
            return BadRequest(ApiResponse<string>.FailureResponse(ConfigItems.FailedToDelete,400));
        }
        [HttpPost("getattendancegrid")]
        [Authorize(Roles = Roles.Manager)]
        public async Task<IActionResult> GetEmployeAttendance([FromBody] EmployeeAttendaceDetailDto request)
        {
            AttendanceDetailResponseDto response =await _employeeAttendance.GetEmployeeAttendance(request);
            return Ok(ApiResponse<AttendanceDetailResponseDto>.SuccessResponse(response));
        }
    }
    
}