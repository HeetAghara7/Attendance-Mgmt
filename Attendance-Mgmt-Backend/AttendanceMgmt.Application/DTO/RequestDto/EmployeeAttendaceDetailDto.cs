using System.ComponentModel.DataAnnotations;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class EmployeeAttendaceDetailDto
{
    [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
    public int Month { get; set; }
    [Range(2000, 2100, ErrorMessage = "Invalid year")]
    public int Year { get; set; }
    public int EmployeeId { get; set; }
}
