using System;

namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class MonthlyAttendanceResponseDto
{
    public int EmployeeId { get; set; }
    public string Month { get; set; } = string.Empty;
    public List<AttendanceResponsedto> Days { get; set; } = [];

}
