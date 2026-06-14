using System.ComponentModel.DataAnnotations;
namespace AttendanceMgmt.Application.DTO.RequestDto;

public class UserGridRequestDto
{
    public int PageNumber { get; set; } = 1 ;
    
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; } = string.Empty;
    public string? SortDir { get; set; } = string.Empty;
    public bool? isActive { get; set; }
}
