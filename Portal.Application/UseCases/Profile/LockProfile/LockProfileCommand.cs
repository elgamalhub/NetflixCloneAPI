using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.LockProfile;

public class LockProfileCommand : IRequest<ApiResponse<object>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
 public bool IsLocked { get; set; }
 public string? PinCode { get; set; } // Optional: set PIN when locking/unlocking
}
