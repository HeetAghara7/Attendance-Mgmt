using System.ComponentModel.DataAnnotations.Schema;
using AttendanceMgmt.Domain.Static;

namespace AttendanceMgmt.Domain.Entities;

public class LeaveBalance
{
    public int Id { get; set; }
    [ForeignKey(nameof(User))]
    public int EmployeeId { get; set; }
    public User User { get; set; }=null!;
    public int AllocatedPaidLeave { get; set; } = DefaultLeave.DefaultPaidLeave;
    public int CarryForwardPaidLeave { get; set; }
    public int TotalPaidLeave { get; set; } 
    public int UsedPaidLeave { get; set; } = DefaultLeave.DefaultUsedLeave;
    public int UsedUnpaidLeave { get; set; } = DefaultLeave.DefaultUsedLeave;
    public int Year { get; set; }
}
