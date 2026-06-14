namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class ManagerLeaveRequestPagedDto
{
    public int TotalRecored { get; set; }
    public List<ManagerLeaveRequestGrid> Data { get; set; } =new();
}
