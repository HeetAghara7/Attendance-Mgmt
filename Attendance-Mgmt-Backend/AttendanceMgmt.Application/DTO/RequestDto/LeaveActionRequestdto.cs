using System.ComponentModel.DataAnnotations;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class LeaveActionRequestdto
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string? ManagerComment { get; set; }
}
