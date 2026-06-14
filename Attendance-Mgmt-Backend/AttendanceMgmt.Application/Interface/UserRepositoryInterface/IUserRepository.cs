using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Application.Interface;

public interface IUserRepository
{
    Task<User> AddAsync(User user);
    Task<bool> IsEmailExistsAsync(string email);
    Task<(List<User> Items, int TotalCount)> GetPagedUsersAsync(
    int skip,
    int take,
    string? sortBy,
    string? sortDir,
    bool? isActive);
}
