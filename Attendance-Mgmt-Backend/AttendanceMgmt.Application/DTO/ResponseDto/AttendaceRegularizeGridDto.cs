namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class AttendaceRegularizeGridDto
{
    public int Id { get; set; }
    public string? Name { get; set; } = null!;
    public string? Reason {get; set;}
    public DateOnly Date { get; set; }
    public string CurrentStatus { get; set; } = null!;
    public string? RequestedStatus { get; set; } 
    public string CuurentType { get; set; } = null!;
    public string? RequestedType { get; set; } 
    public string Status {get; set;} = null!;
}
