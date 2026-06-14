namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class UserPagedResponseDto
{
    public List<UserGridResponseDto> Data { get; set; } = new();
    public int Record { get; set; }
}
