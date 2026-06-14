namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class WeeklyAttendanceChartDto
{
    public string Day { get; set; } = string.Empty;
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public int HalfDayCount { get; set; }
}
