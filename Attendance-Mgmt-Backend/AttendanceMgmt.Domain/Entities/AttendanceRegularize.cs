using System.ComponentModel.DataAnnotations.Schema;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Domain.Entities;

public class AttendanceRegularize
{
    public int Id { get; set; }
    public int AttendanceId { get; set; }
    [ForeignKey(nameof(AttendanceId))]
    public Attendance Attendance { get; set; } = null!;
    public int EmployeeId { get; set; }
    [ForeignKey(nameof(EmployeeId))]
    public User Employee { get; set; } = null!;
    public AttendanceStatus? RequestedStatus { get; set; }
    public AttendanceType? RequestedAttendanceType { get; set; }
    public AttendanceStatus CurrentStatus { get; set; }
    public AttendanceType CurrentAttendanceType { get; set; }
    public string Reason { get; set; } = null!;
    public RegularizationStatus Status { get; set; }
    public string? ManagerRemark { get; set; }
    public int? ActionBy { get; set; }
    [ForeignKey(nameof(ActionBy))]
    public User? ActionByUser { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ActionAt { get; set; }
}   
