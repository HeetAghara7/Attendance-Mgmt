using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class LoginResponseDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; set; }
    public string Role { get; set; } =string.Empty;
}
