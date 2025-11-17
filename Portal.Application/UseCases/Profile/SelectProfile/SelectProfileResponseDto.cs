namespace Portal.Application.UseCases.Profile.SelectProfile;

public class SelectProfileResponseDto
{
    public string AccessToken { get; set; } = null!;
  public string RefreshToken { get; set; } = null!;
    public Guid ProfileId { get; set; }
    public string ProfileName { get; set; } = null!;
    public string ProfileType { get; set; } = null!;
}
