using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Service.PublicHolidayService;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{

    private readonly AppDbContext _context;
    public IGenericRepository<Leave> Leaves { get; }
    public IGenericRepository<LeaveBalance> LeaveBalances { get; }
    public IGenericRepository<Attendance> Attendances {get;}
    public IGenericRepository<PublicHoliday> PublicHolidays {get ;}
    public IGenericRepository<User> Users {get;}
    public IGenericRepository<AttendanceRegularize> AttendanceRegularizes { get; set; }
    public UnitOfWork(AppDbContext context)
    {
        _context = context ;

        Leaves = new GenericRepository<Leave>(_context);
        LeaveBalances = new GenericRepository<LeaveBalance>(_context);
        Attendances = new GenericRepository<Attendance>(_context);
        PublicHolidays = new GenericRepository<PublicHoliday> (_context);
        Users = new GenericRepository<User>(_context);
        AttendanceRegularizes = new GenericRepository<AttendanceRegularize>(_context);
    }
   
    public async Task<int> SaveChangesAsync()
    {
       return await _context.SaveChangesAsync();
    }

}
