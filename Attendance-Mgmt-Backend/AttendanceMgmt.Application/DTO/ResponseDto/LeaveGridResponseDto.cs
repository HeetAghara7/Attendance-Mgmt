using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class LeaveGridResponseDto
{
    public int Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int TotalDays { get; set; }
    public string Reason { get; set; }=null!;
    public string Status { get; set; }=null!;
    public string Type { get; set; }=null!;
    public string? ManagerComment { get; set; }
}
