using MediatR;
using Portal.Application.DTOs.Profile;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.GetUserProfiles;

public class GetUserProfilesQuery : IRequest<ApiResponse<GetUserProfilesResponseDto>>
{
    public Guid UserId { get; set; }
}
