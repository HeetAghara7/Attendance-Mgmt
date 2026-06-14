namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class LeaveBalanceResponse
{
    public int Year { get; set; }
    public int AllocatedPaidLeave{get; set;}
    public int TotalPaidLeave { get; set; }
    public int UsedPaidLeave { get; set; }
    public int UsedUnpaidLeave { get; set; }
    public int CarryForwardPaidLeave { get; set; }
    
}
