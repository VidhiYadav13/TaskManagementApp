namespace TaskManagementApp.Application.Common;

public class ServiceResult<T>
{
    public bool Succeeded { get; init; }
    public T? Data { get; init; }
    public string? ErrorMessage { get; init; }
    public string? ErrorField { get; init; }
    public int StatusCode { get; init; } = 200;

    public static ServiceResult<T> Ok(T data, int statusCode = 200) =>
        new() { Succeeded = true, Data = data, StatusCode = statusCode };

    public static ServiceResult<T> Fail(string message, string? field = null, int statusCode = 400) =>
        new() { Succeeded = false, ErrorMessage = message, ErrorField = field, StatusCode = statusCode };
}

public class ServiceResult
{
    public bool Succeeded { get; init; }
    public string? ErrorMessage { get; init; }
    public string? ErrorField { get; init; }
    public int StatusCode { get; init; } = 200;

    public static ServiceResult Ok(int statusCode = 200) =>
        new() { Succeeded = true, StatusCode = statusCode };

    public static ServiceResult Fail(string message, string? field = null, int statusCode = 400) =>
        new() { Succeeded = false, ErrorMessage = message, ErrorField = field, StatusCode = statusCode };
}
