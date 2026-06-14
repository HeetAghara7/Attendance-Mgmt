namespace AttendanceMgmt.Application.Interface.AuthServiceInterface;

public interface ITokenService
{
    string CreateToken(int id , string role ,  string email);
}
