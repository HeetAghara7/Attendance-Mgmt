using System;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class AttendanceResponsedto
{
    public int AttendanceId { get; set; }
    public DateOnly Date { get; set; }
    public string DayType { get; set; }=string.Empty;
    public string? Status { get; set; }
    public string? AttendanceType { get; set; }
    public bool IsMarkable { get; set; }
    public bool IsEditable { get; set; }
    public string? HolidayName { get; set; }
    public string? LeaveType { get; set; }
}
