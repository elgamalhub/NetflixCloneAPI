namespace Portal.Shared.DTOs;

public class ApiResponse<T>
{
    public T? Value { get; set; }
    public bool IsSuccess { get; set; }
    public bool IsFailure => !IsSuccess;
    public ErrorDto Error { get; set; } = new();
    public bool HasValidationErrors { get; set; }
    public List<ValidationErrorDto> ValidationErrors { get; set; } = new();

    public static ApiResponse<T> Success(T value)
    {
        return new ApiResponse<T>
        {
        Value = value,
         IsSuccess = true,
    HasValidationErrors = false
 };
    }

    public static ApiResponse<T> Failure(string code, string message)
 {
        return new ApiResponse<T>
 {
   IsSuccess = false,
            Error = new ErrorDto { Code = code, Message = message },
            HasValidationErrors = false
        };
    }

    public static ApiResponse<T> ValidationFailure(List<ValidationErrorDto> validationErrors)
    {
        return new ApiResponse<T>
        {
 IsSuccess = false,
    HasValidationErrors = true,
      ValidationErrors = validationErrors
    };
    }
}

public class ErrorDto
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class ValidationErrorDto
{
    public string Code { get; set; } = string.Empty;
 public string Message { get; set; } = string.Empty;
}
