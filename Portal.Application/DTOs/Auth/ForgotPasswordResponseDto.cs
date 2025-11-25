namespace Portal.Application.DTOs.Auth;

public class ForgotPasswordResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; } // For testing purposes in Swagger
}
