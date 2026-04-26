namespace Eventhandler.Models.DTOs.Shared;

public class ApiResponseDto<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public int? StatusCode { get; set; }  // Optionnel : code HTTP

    public static ApiResponseDto<T> Ok(T data, string message = "Succès", int statusCode = 200)
    {
        return new ApiResponseDto<T>
        {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = statusCode
        };
    }

    public static ApiResponseDto<T> Ok(string message = "Succès", int statusCode = 200)
    {
        return new ApiResponseDto<T>
        {
            Success = true,
            Message = message,
            StatusCode = statusCode
        };
    }

    public static ApiResponseDto<T> Fail(string message, List<string>? errors = null, int statusCode = 400)
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            Errors = errors,
            StatusCode = statusCode
        };
    }
}