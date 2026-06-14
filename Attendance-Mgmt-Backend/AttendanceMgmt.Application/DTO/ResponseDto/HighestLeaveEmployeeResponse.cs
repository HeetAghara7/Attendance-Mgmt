namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class HighestLeaveEmployeeResponse
{
    public int Id { get; set; }
    public string Name { get; set; }=null!;
    public int Leave { get; set; }
}
