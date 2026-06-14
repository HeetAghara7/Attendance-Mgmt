using System.ComponentModel.DataAnnotations;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class LeaveGridRequestDto
{
    public int PageNumber { get; set; }=1;
    [Range(1, 100)]
    public int PageSize { get; set; } =10;
    [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
    public int? Month { get; set; } 
    [Range(2000, 2100, ErrorMessage = "Invalid year")]
    public int? Year { get; set; } 
    public LeaveStatus? Status { get; set; }
    public string? Search { get; set; }
}
