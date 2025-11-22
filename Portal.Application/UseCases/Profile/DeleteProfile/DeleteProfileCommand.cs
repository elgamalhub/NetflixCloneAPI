using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.DeleteProfile;

public class DeleteProfileCommand : IRequest<ApiResponse<object>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
}
