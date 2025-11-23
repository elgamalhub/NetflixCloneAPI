namespace Portal.Application.DTOs.Auth;

public class UpdatePasswordResponseDto
{
    public bool IsUpdated { get; set; }
    public string Message { get; set; } = string.Empty;
}