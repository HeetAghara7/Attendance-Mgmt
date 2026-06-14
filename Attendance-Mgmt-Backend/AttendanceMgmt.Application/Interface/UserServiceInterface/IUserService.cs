using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;

namespace AttendanceMgmt.Application.Interface;

public interface IUserService
{
    Task<ApiResponse<string>> CreateUserAsync(UserRequestDto request, int adminId);
    Task<ApiResponse<UserProfileDto>> GetProfileAsync(int id);
    Task<UserPagedResponseDto> GetUserGridAsync(UserGridRequestDto request);
    Task<bool> DeleteEmployee(int id , int userid);
}

