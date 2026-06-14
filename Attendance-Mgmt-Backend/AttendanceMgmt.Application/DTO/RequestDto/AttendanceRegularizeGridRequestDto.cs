using System.ComponentModel.DataAnnotations;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class AttendanceRegularizeGridRequestDto
{
     public int PageNumber { get; set; }=1;
    [Range(1, 100)]
    public int PageSize { get; set; } =10;
    public RegularizationStatus? status { get; set; }
    public string? Search { get; set; }
}
