using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface.PublicHolidayRepositoryInterface;

public interface IPublicHolidayRepository
{
    Task<bool> IsAnyHoliday (DateOnly date);
    Task<List<PublicHoliday>> GetHoliday(int year);
}
