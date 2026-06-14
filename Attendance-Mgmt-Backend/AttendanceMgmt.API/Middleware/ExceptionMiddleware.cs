using System.Net;
using System.Text.Json;
using AttendanceMgmt.Application.DTOs;
using AttendanceMgmt.Domain.Exceptions;

namespace AttendanceMgmt.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

        ApiResponse<object> response;

        switch (exception)
        {
            case BaseException baseException:

                context.Response.StatusCode = baseException.StatusCode;

                response = ApiResponse<object>.FailureResponse(
                    baseException.Message,
                    baseException.StatusCode,
                    new List<string> { baseException.Message }
                );

                break;

            case UnauthorizedAccessException:

                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

                response = ApiResponse<object>.FailureResponse(
                    "Unauthorized",
                    401,
                    new List<string> { "You are not authorized" }
                );

                break;

            case KeyNotFoundException:

                context.Response.StatusCode = (int)HttpStatusCode.NotFound;

                response = ApiResponse<object>.FailureResponse(
                    "Resource not found",
                    404,
                    new List<string> { exception.Message }
                );

                break;

            case Microsoft.EntityFrameworkCore.DbUpdateException dbEx:

                context.Response.StatusCode = (int)HttpStatusCode.Conflict;

                response = ApiResponse<object>.FailureResponse(
                    "Database save error",
                    409,
                    new List<string>
                    {
                        dbEx.InnerException?.Message ?? dbEx.Message
                    }
                );

                break;

            default:

                context.Response.StatusCode =
                    (int)HttpStatusCode.InternalServerError;

                response = ApiResponse<object>.FailureResponse(
                    "Internal server error",
                    500,
                    new List<string>
                    {
                        "Something went wrong. Please try again later."
                    }
                );

                break;
        }

        var json = JsonSerializer.Serialize(
            response,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

        await context.Response.WriteAsync(json);
    }
}