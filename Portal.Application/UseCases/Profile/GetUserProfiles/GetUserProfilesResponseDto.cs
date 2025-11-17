using Portal.Application.DTOs.Profile;

namespace Portal.Application.UseCases.Profile.GetUserProfiles;

public class GetUserProfilesResponseDto
{
    public List<ProfileDto> Profiles { get; set; } = new();
}
