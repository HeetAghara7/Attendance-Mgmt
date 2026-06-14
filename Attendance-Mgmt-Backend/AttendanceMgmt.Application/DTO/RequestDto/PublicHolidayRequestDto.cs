using System.ComponentModel.DataAnnotations;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class PublicHolidayRequestDto
{
    [MaxLength(50)]
    public required string Name { get; set; }
    public required DateOnly Date{get ;  set;}
    
}
