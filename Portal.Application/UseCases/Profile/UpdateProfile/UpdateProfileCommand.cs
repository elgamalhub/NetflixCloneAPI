using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.UpdateProfile;

public class UpdateProfileCommand : IRequest<ApiResponse<object>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
 public string Name { get; set; } = string.Empty;
 public string Email { get; set; } = string.Empty;
 public string? GameHandler { get; set; }
}
