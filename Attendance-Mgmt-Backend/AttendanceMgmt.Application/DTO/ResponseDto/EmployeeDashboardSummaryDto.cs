namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class EmployeeDashboardSummaryDto
{
    public int AvailablePaidLeave { get; set; }
    public int UsedPaidLeave { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public int FirstHalfDays { get; set; }
    public int SecondHalfDays { get; set; }
}
