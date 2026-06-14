using AttendanceMgmt.Application.DTO.ResponseDto;

public class AttendanceDetailResponseDto
{
    public string EmployeeName { get; set; } = null!;
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public int HolidayDays { get; set; }
    public int WeekendDays { get; set; }
    public int TotalWorkingDays { get; set; }
    public List<EmployeeAttendanceGrid> Days { get; set; } = new();
}