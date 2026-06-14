using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Exceptions;

namespace AttendanceMgmt.Application.Service.UserService;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _uow;
    public UserService(IUserRepository userRepository, IUnitOfWork uow)
    {
        _userRepository = userRepository;
        _uow = uow;
    }
    public async Task<ApiResponse<string>> CreateUserAsync(UserRequestDto request, int adminId)
    {
        if (await _userRepository.IsEmailExistsAsync(request.Email))
        {
            return ApiResponse<string>.FailureResponse(
                ConfigItems.EmailExists,
                400
            );
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password.Trim()),
            Role = Domain.Enums.UserRole.Employe,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = adminId
        };

        await _userRepository.AddAsync(user);

        return ApiResponse<string>.SuccessResponse(
            null!,
            ConfigItems.UserCreated,
            201
        );
    }

    public async Task<bool> DeleteEmployee(int id, int userid)
    {
        User? employee = await _uow.Users.GetByIdAsync(id);
        if (employee == null)
        {
            throw new NotFoundException(ConfigItems.Usernotfound);
        }
        employee.IsActive = false;
        employee.ModifyAt = DateTime.UtcNow;
        employee.ModifyBy = userid;
        _uow.Users.Update(employee);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<ApiResponse<UserProfileDto>> GetProfileAsync(int id)
    {
        User? person = await _uow.Users.GetByIdAsync(id);
        if (person == null)
        {
            return ApiResponse<UserProfileDto>.FailureResponse(
                ConfigItems.Usernotfound,
                404
            );
        }

        var profile = new UserProfileDto
        {
            Name = person.Name,
            Email = person.Email,
            MobileNumber = person.PhoneNumber
        };

        return ApiResponse<UserProfileDto>.SuccessResponse(
            profile,
            null!,
            200
        );
    }

    public async Task<UserPagedResponseDto> GetUserGridAsync(UserGridRequestDto request)
    {
        int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
        int skip = (request.PageNumber > 1 ? request.PageNumber - 1 : 0) * pageSize;
        var sortBy = request.SortBy;
        var sortDir = request.SortDir;

        var (users, totalCount) = await _userRepository.GetPagedUsersAsync(
            skip,
            pageSize,
            sortBy,
            sortDir,
            request.isActive
        );

        var data = users.Select(u => new UserGridResponseDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            MobileNumber = u.PhoneNumber,
            isActive = u.IsActive
        }).ToList();

        return new UserPagedResponseDto
        {
            Data = data,
            Record = totalCount
        };
    }
}
