namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class LeavePagedResponseDto
{
    public int TotalRecords { get; set; }
    public List<LeaveGridResponseDto> Data { get; set; } = new();
}
