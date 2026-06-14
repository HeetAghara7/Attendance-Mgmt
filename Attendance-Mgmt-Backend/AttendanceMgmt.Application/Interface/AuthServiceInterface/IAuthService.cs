using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;

namespace AttendanceMgmt.Application.Interface.IAuthServiceInterface;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync (LoginRequestDto request);
}
