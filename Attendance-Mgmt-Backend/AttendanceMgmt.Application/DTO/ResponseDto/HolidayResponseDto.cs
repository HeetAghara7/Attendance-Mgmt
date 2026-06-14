namespace AttendanceMgmt.Application.DTO.ResponseDto;

public class HolidayResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } =string.Empty;
    public DateOnly Date { get; set; }
}
