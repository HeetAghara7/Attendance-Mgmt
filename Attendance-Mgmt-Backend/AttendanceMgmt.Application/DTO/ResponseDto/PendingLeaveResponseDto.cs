namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class PendingLeaveResponseDto
{
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int TotalDays { get; set; }
    public string LeaveType { get; set; }=null!;
}
