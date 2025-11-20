using MediatR;
using Portal.Application.DTOs.Profile;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.CreateProfile;

public class CreateProfileCommand : IRequest<ApiResponse<CreateProfileResponseDto>>
{
    public Guid UserId { get; set; } // Added for controller to set
    public string Name { get; set; } = string.Empty;
    public Guid ProfileTypeId { get; set; }
    public string? AvatarUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsLocked { get; set; } = false;
    public string? Email { get; set; }
}
