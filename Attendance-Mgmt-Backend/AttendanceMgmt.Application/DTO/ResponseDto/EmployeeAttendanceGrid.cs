namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class EmployeeAttendanceGrid
{
    public DateOnly Date { get; set; }
    public string? Status { get; set; }
    public string? type { get; set; }
    public string? Holiday { get; set; }
    public string? Leave { get; set; }
}
