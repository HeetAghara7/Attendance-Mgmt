using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface.AuthReposiotyInterface;

public interface IAuthRepository
{
    Task<User?> GetEmailAsync (string email);
}
