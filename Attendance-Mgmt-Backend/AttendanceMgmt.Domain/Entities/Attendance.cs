using System;
using System.ComponentModel.DataAnnotations.Schema;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Domain.Entities;

public class Attendance
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    [ForeignKey(nameof(EmployeeId))]
    public User Employee { get; set; } = null!;
    public AttendanceStatus Status { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceType? AttendanceType { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public int? ModifiedBy { get; set; }

    [ForeignKey(nameof(ModifiedBy))]
    public User? ModifiedByUser { get; set; }
    public ICollection<AttendanceRegularize> AttendanceRegularizes {get; set;} = [];

}