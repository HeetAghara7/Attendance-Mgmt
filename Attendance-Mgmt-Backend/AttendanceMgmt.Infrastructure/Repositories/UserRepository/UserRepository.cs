using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<User> AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<(List<User> Items, int TotalCount)> GetPagedUsersAsync(int skip, int take, string? sortBy, string? sortDir, bool? isActive)
    {
        IQueryable<User> query = _context.Users.Where(x=>isActive == null ? x.IsActive == true : x.IsActive == isActive && x.Role == UserRole.Employe).AsNoTracking();
    
        bool asc = sortDir?.ToLower() == "asc";
        query = sortBy?.ToLower() switch
        {
            "name" => asc ? query.OrderBy(x => x.Name) : query.OrderByDescending(x => x.Name),
            "email" => asc ? query.OrderBy(x => x.Email) : query.OrderByDescending(x => x.Email),
            _ => asc ? query.OrderBy(x => x.Id) : query.OrderByDescending(x => x.Id),
        };
        int totalCount = await query.CountAsync();
        List<User> items = await query
       .Skip(skip)
       .Take(take)
       .ToListAsync();

        return (items, totalCount);

    }

    public async Task<bool> IsEmailExistsAsync(string email)
    {
        return await _context.Users.AnyAsync(x => x.Email == email);
    }

}
