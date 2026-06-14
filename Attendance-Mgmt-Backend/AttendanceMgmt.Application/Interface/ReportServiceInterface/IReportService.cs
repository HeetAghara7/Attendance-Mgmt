using AttendanceMgmt.Application.DTO.RequestDto;

namespace AttendanceMgmt.Application.Interface.ReportServiceInterface;

public interface IReportService
{
     Task<byte[]> GenerateReportAsync(ReportGenerationRequestDto request);
}
