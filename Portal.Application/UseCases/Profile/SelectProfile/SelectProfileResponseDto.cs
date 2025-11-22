namespace Portal.Application.UseCases.Profile.SelectProfile;

public class SelectProfileResponseDto
{
    public string? Message { get; set; }
    public string? Otp { get; set; } // For locked profile OTP response
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public Guid? ProfileId { get; set; }
    public string? ProfileName { get; set; }
    public string? ProfileType { get; set; }
}
