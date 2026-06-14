using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public int? ModifyBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifyAt { get; set; }
    public ICollection<Attendance> EmployeeAttendances { get; set; } = [];
    public ICollection<Attendance> ModifiedAttendances { get; set; } = [];
    public ICollection<PublicHoliday> CreatedHolidays { get; set; } = [];
    public ICollection<Leave> Leaves { get; set; } = [];
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = [];
    public ICollection<AttendanceRegularize> EmployeeAttendanceRegularizes { get; set; } = [];
    public ICollection<AttendanceRegularize> ActionAttendanceRegularizes { get; set; } = [];
}
