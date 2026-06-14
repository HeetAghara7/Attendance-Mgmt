using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Interface.PublicHolidayRepositoryInterface;
using AttendanceMgmt.Application.Interface.PublicHolidayServiceInterface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Exceptions;

namespace AttendanceMgmt.Application.Service.PublicHolidayService;

public class PublicHolidayService : IPublicHolidayService
{
    private readonly IUnitOfWork _uow;
    private readonly IPublicHolidayRepository _holidayRepository;
    public PublicHolidayService(IPublicHolidayRepository holidayRepository, IUnitOfWork uow)
    {
        _holidayRepository = holidayRepository;
        _uow = uow;
    }
    public async Task<string> AddPublicHoliday(PublicHolidayRequestDto request, int id)
    {
        if (request.Date <= DateOnly.FromDateTime(DateTime.Today))
        {
            throw new BadRequestException(ConfigItems.InvalidHolidayDate);
        }
        bool isExists = await _holidayRepository.IsAnyHoliday(request.Date);
        if (isExists)
        {
            throw new ConflictException(ConfigItems.HolidayExists);
        }
        PublicHoliday publicHoliday = new PublicHoliday
        {
            Name = request.Name,
            Date = request.Date,
            CreatedBy = id,
        };
        await _uow.PublicHolidays.AddAsync(publicHoliday);
        await _uow.SaveChangesAsync();
        return ConfigItems.HolidayAdded;

    }

    public async Task<List<HolidayResponseDto>> GetHoliday(int year)
    {
        List<PublicHoliday> holidays = await _holidayRepository.GetHoliday(year);

        return holidays.Select(h => new HolidayResponseDto
        {   Id = h.Id,
            Name = h.Name,
            Date = h.Date
        }).ToList();
    }

    public async Task<bool> RemoveHoliday(int id)
    {
        PublicHoliday? holiday = await _uow.PublicHolidays.GetByIdAsync(id);
        if (holiday == null)
        {
            throw new NotFoundException(ConfigItems.HolidayNotFound);
        }
        if (holiday.Date < DateOnly.FromDateTime(DateTime.Today.AddDays(2)))
        {
            throw new BadRequestException(ConfigItems.HolidayCantDelete);
        }
        _uow.PublicHolidays.Delete(holiday);
        await _uow.SaveChangesAsync();
        return true;
    }
}
