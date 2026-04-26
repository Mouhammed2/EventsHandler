namespace Eventhandler.Models.Shared;

public class ApiResponseDto<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get
; set; }

    public ApiResponseDto() { }

    public ApiResponseDto(bool success, string message, T? data = default)
    {
        Success = success;
        Message = message;
        Data = data;
    }

    public static ApiResponseDto<T> Ok(T data, string message = "Succès")
        => new(true, message, data);

    public static ApiResponseDto<T> Fail(string message, T? data = default)
        => new(false, message, data);
}
