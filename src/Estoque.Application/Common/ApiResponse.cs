namespace Estoque.Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse<T> doSuccess(T data, string? message = null)
        => new ApiResponse<T> { Success = true, Data = data, Message = message };

    public static ApiResponse<T> doFailure(List<string> errors, string? message = null)
        => new ApiResponse<T> { Success = false, Errors = errors, Message = message };
}
