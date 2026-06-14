using System.Text;
using AttendanceMgmt.API.Middleware;
using AttendanceMgmt.Application.Interface;
using AttendanceMgmt.Application.Service.PasswordService;
using AttendanceMgmt.Application.Service.UserService;
using AttendanceMgmt.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using AttendanceMgmt.Application.Interface.IAuthServiceInterface;
using AttendanceMgmt.Application.Service;
using AttendanceMgmt.Application.Interface.AuthServiceInterface;
using AttendanceMgmt.Application.Service.AuthServices;
using AttendanceMgmt.Application.Interface.AuthReposiotyInterface;
using AttendanceMgmt.Infrastructure.Repositories;
using AttendanceMgmt.Application.Interface.AttendanceServiceInterface;
using AttendanceMgmt.Application.Service.AttendanceServices;
using Microsoft.AspNetCore.Mvc;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Application.Interface.PublicHolidayServiceInterface;
using AttendanceMgmt.Application.Service.PublicHolidayService;
using AttendanceMgmt.Application.Interface.PublicHolidayRepositoryInterface;
using AttendanceMgmt.Infrastructure.Repositories.PublicHolidayRepository;
using AttendanceMgmt.Application.Interface.LeaveServiceInterface;
using AttendanceMgmt.Application.Service.LeaveService;
using AttendanceMgmt.Application.Interface.LeaveRepositoryInterface;
using AttendanceMgmt.Infrastructure.ExternalService;
using AttendanceMgmt.Infrastructure.Repositories.LeaveRepository;
using Microsoft.AspNetCore.RateLimiting;
using AttendanceMgmt.Domain.ConfigItems;
using AttendanceMgmt.Application.Service.LeaveBalanceService;
using AttendanceMgmt.Infrastructure.Repositories.LeaveBalanceRepository;
using AttendanceMgmt.Application.Interface.DashBoardServiceInterface;
using AttendanceMgmt.Application.Service.DashboardService;
using AttendanceMgmt.Application.Interface.DsshboardRepositoryInterface;
using AttendanceMgmt.Infrastructure.Repositories.DashboardRepository;
using AttendanceMgmt.Application.NotificationService;
using AttendanceMgmt.Application.Interface.ReportServiceInterface;
using AttendanceMgmt.Application.Interface.ReportGenerationRepositoryInterface;
using AttendanceMgmt.Application.Service.AttendanceRegularizeService;
using AttendanceMgmt.Application.Interface.AttedanceRegularizeREpositoryInterface;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddSignalR();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConvention();
});

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceReposioty>();
builder.Services.AddScoped<IPublicHolidayService, PublicHolidayService>();
builder.Services.AddScoped<IPublicHolidayRepository, PublicHolidayRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ILeaveService, LeaveService>();
builder.Services.AddScoped<ILeaveRepository, LeaveRepository>();
builder.Services.AddHostedService<AttendanceFillingService>();
builder.Services.AddHostedService<LeaveCarryForwardService>();
builder.Services.AddScoped<ILeaveApproveService, LeaveApproveService>();
builder.Services.AddScoped<IEmployeeAttendance, EmployeeAttendanceService>();
builder.Services.AddScoped<IFillAttendanceService, FillAttendanceService>();
builder.Services.AddScoped<ILeaveBalanceRepository, LeaveBalanceRepository>();
builder.Services.AddScoped<ILeaveBalanceService, LeaveBalanceService>();
builder.Services.AddScoped<IEmployeeDashboardService, EmployeeDashboardService>();
builder.Services.AddScoped<IEmployeeDashboardRepository, EmployeeDashboardRepository>();
builder.Services.AddScoped<IManagerDashboardService, ManagerDashboardService>();
builder.Services.AddScoped<IManagerDashboardRepository, ManagerDashboardRepository>();
builder.Services.AddScoped<IReportService,ReportService>();
builder.Services.AddScoped<IReportRepository,ReportRepository>();
builder.Services.AddScoped<IAttendanceRegularizeService,AttendanceRegularizeService>();
builder.Services.AddScoped<IAttendanceRegularizeRepository,AttendanceRegularizeRepository>();
// JWT Authentication

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey),

        RoleClaimType = System.Security.Claims.ClaimTypes.Role,
        NameClaimType = System.Security.Claims.ClaimTypes.Email,

        ClockSkew = TimeSpan.Zero
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];

            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) &&
                path.StartsWithSegments("/notificationHub"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4300")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        var response = ApiResponse<object>.FailureResponse(
            "Validation failed",
            400,
            errors
        );

        return new BadRequestObjectResult(response);
    };
});
builder.Services.AddRateLimiter(options =>
{
     options.AddSlidingWindowLimiter("sliding", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.SegmentsPerWindow = 6;
        opt.QueueLimit = 0;
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        context.HttpContext.Response.ContentType = "application/json";

        var response = ApiResponse<string>.FailureResponse(
            message: ConfigItems.TooManyRequests,
            statusCode: 429,
            errors: new List<string>
            { ConfigItems.TooManyRequests }
        );
        await context.HttpContext.Response.WriteAsJsonAsync(response, token);
    };
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>("/notificationHub");


app.Run();