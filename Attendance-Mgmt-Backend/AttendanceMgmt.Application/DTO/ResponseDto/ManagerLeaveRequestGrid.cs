namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class ManagerLeaveRequestGrid
{
    public int id { get; set; }
    public int EmployeeId { get; set; }
    public string Name { get; set; } = null!;
    public string Reason { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int TotalDay { get; set; }
    public string LeaveStatus { get; set; } = null!;
    public string LeaveType { get; set; }=null!;
}
