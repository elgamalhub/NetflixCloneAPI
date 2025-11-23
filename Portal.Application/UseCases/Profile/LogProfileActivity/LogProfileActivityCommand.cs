using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.LogProfileActivity;

public class LogProfileActivityCommand : IRequest<ApiResponse<object>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
 public Guid ContentId { get; set; }
}
