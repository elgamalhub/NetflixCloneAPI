
using MediatR;
using Portal.Application.DTOs.Profile;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Profile.TransferProfile;

public class TransferProfileCommand : IRequest<ApiResponse<TransferProfileResponse>>
{
    public string Email { get; set; } = string.Empty;
    public Guid ProfileId { get; set; }
}