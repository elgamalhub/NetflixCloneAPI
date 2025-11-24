namespace Portal.Application.DTOs.Auth;

public class VerifyOtpRequestDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Otp { get; set; } = null!;
}

public class VerifyOtpResponseDto
{
    public string AccessToken { get; set; } = null!;
    public string ExpiresIn { get; set; } = null!;
    public string RefreshExpiresIn { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public string TokenType { get; set; } = "Bearer";
    public string SessionState { get; set; } = null!;
    public string Scope { get; set; } = "openid profile email";
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}
