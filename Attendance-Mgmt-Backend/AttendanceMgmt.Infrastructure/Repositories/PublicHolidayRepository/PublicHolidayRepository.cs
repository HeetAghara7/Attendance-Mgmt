using AttendanceMgmt.Application.Interface.PublicHolidayRepositoryInterface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories.PublicHolidayRepository;

public class PublicHolidayRepository : IPublicHolidayRepository
{
    private readonly AppDbContext _context;
    public PublicHolidayRepository(AppDbContext cpntext)
    {
        _context = cpntext ;
    }

    public async Task<List<PublicHoliday>> GetHoliday(int year)
    {
        return await _context.PublicHolidays.Where(x=>x.Date.Year == year).ToListAsync();
    }

    public async Task<bool> IsAnyHoliday(DateOnly date)
    {
        return await _context.PublicHolidays.AnyAsync(x=>x.Date == date);
    }

}
