using System.ComponentModel.DataAnnotations.Schema;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Domain.Entities;

public class Leave
{
    public int Id { get; set; }
     [ForeignKey(nameof(User))]
    public int EmployeeId { get; set; }
    public User User { get; set; } = null!;
    public required string Reason { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int TotalDays { get; set; }
    public LeaveStatus Status { get; set; }
    public LeaveType Type { get; set; }
    public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
    public string? ManagerComment {get; set;}
    public int? ApprovedBy { get; set; }
    public DateTime? ModifyAt { get; set; }
}
