namespace Portal.Application.DTOs.Auth;

public class VerifyResetTokenResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsValid { get; set; }
}
