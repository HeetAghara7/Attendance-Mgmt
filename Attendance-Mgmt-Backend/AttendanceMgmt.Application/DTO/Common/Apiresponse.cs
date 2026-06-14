namespace AttendanceMgmt.Application.DTOs;

public class ApiResponse<T>
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public T? Data { get; set; }

    public List<string>? Errors { get; set; }

    public int StatusCode { get; set; }

    // Success Response
    public static ApiResponse<T> SuccessResponse(
        T data,
        string message = "Success",
        int statusCode = 200)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = statusCode
        };
    }

    // Failure Response
    public static ApiResponse<T> FailureResponse(
        string message,
        int statusCode = 400,
        List<string>? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors,
            StatusCode = statusCode
        };
    }
}