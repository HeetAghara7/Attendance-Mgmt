using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface.PublicHolidayServiceInterface;

public interface IPublicHolidayService
{
    Task<string> AddPublicHoliday (PublicHolidayRequestDto request , int id);
    Task<bool> RemoveHoliday(int id);
    Task<List<HolidayResponseDto>> GetHoliday(int year);
}
