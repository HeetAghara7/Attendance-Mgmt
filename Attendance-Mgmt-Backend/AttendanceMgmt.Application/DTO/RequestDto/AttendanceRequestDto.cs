using System.ComponentModel.DataAnnotations;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class AttendanceRequestDto
{
    [Required]
    [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
    public int Month { get; set; }

    [Required]
    [Range(2000, 2100, ErrorMessage = "Invalid year")]
    public int Year { get; set; }
}
