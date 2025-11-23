using MediatR;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.Profile;

namespace Portal.Application.UseCases.Profile.GetProfileById;

public class GetProfileByIdQuery : IRequest<ApiResponse<ProfileDetailsDto>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }

}
