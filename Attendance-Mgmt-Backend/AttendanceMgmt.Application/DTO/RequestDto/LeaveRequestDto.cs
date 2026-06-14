using System.ComponentModel.DataAnnotations;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class LeaveRequestDto
{
    [MaxLength(250)]
    public required string Reason { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public LeaveType LeaveType { get; set; }
}
