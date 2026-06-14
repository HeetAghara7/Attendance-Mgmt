using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class LeaveBalanceResponseDto
{
    public int id { get; set; }
    public string Name { get; set; }=null!;
    public int Year { get; set; }
    public List<LeaveBalanceResponse> Balances{get; set;}=new();
}
