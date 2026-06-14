using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class AttendaceRegularizeRequestDto
{
    
    public int AttendanceId { get; set; }
    public AttendanceStatus PrviousStatus { get; set; }
    public AttendanceStatus? RequestedStatus { get; set; }
    public AttendanceType PreviousType { get; set; }
    public AttendanceType? RequestedType { get; set; }
    public string? Reason { get; set; }
}
