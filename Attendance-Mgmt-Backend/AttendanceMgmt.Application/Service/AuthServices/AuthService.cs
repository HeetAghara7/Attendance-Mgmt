using AttendanceMgmt.Application.DTO.RequestDto;
using AttendanceMgmt.Application.DTO.ResponseDto;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Interface.AuthReposiotyInterface;
using AttendanceMgmt.Application.Interface.AuthServiceInterface;
using AttendanceMgmt.Application.Interface.IAuthServiceInterface;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Exceptions;
using Microsoft.Extensions.Configuration;

namespace AttendanceMgmt.Application.Service;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _repository;
    private readonly IPasswordService _passwordService;
    private readonly IConfiguration _configuration;
    private readonly ITokenService _tokenService;
    public AuthService(IAuthRepository repository, IPasswordService passwordService, IConfiguration configuration, ITokenService tokenService)
    {
        _repository = repository;
        _passwordService = passwordService;
        _configuration = configuration;
        _tokenService = tokenService;
    }
    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        User? admin = await _repository.GetEmailAsync(request.Email);

        if (admin == null)
            throw new BadRequestException(ConfigItems.InvalidEmailOrPassword);

        var isPasswordValid = _passwordService.VerifyPassword(request.Password, admin.Password);

        if (!isPasswordValid)
            throw new BadRequestException(ConfigItems.InvalidEmailOrPassword);

        var accessTokenExpirationMinutes = double.Parse(
        _configuration["JwtSettings:ExpiryMinutes"] ?? "15"
        );

        var accessToken = _tokenService.CreateToken(
            admin.Id,
            admin.Role.ToString(),
            admin.Email
        );

        var accessTokenExpiry = DateTime.UtcNow.AddMinutes(
            accessTokenExpirationMinutes
        );

        return new LoginResponseDto
        {
            Name = admin.Name,
            Email = admin.Email,
            Role = admin.Role.ToString(),
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessTokenExpiry
        };
    }
}
