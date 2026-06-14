namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class AttendaceRegularizePagedDto
{
    public List<AttendaceRegularizeGridDto> Data { get; set; } = new();
    public int Record { get; set; }
}
