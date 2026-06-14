using AttendanceMgmt.Application.Interface;
using BC = BCrypt.Net.BCrypt;
namespace AttendanceMgmt.Application.Service.PasswordService;

public class PasswordService : IPasswordService
{
    private const int WorkFactor = 12;

    public string GenerateHash(string password)
    {
        return BC.HashPassword(password, WorkFactor);
    }

    public bool VerifyPassword(string inputPassword, string storedHash)
    {
        return BC.Verify(inputPassword, storedHash);
    }

}
