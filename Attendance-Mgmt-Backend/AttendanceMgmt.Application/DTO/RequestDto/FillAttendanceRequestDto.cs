using System;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class FillAttendanceRequestDto
{
    public AttendanceType? AttendanceType { get; set; }
    public AttendanceStatus AttendanceStatus { get; set; }
    public DateOnly Date { get; set; }
}