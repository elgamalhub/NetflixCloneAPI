using MediatR;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.Auth;

namespace Portal.Application.Commands.Auth
{
    public class SendActivationLinkCommand : IRequest<ApiResponse<string>>
    {
    public string Email { get; set; } = null!;
    }
}