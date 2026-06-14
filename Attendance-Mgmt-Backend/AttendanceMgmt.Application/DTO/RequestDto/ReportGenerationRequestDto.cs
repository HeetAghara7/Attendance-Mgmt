using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class ReportGenerationRequestDto
{
    public int Year { get; set; }
    public ReportType Type { get; set; }
    public int? Month { get; set; }
}
