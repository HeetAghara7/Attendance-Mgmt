using AttendanceMgmt.Application.Interface.AuthReposiotyInterface;
using AttendanceMgmt.Data;
using AttendanceMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMgmt.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;
    public AuthRepository(AppDbContext context)
    {
        _context=context;
    }
    public async Task<User?> GetEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u=>u.Email == email && u.IsActive == true);
    }

}
