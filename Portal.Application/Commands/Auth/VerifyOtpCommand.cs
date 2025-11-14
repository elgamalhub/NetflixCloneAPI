using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Auth
{
    public class VerifyOtpCommand : IRequest<ApiResponse<VerifyOtpResponseDto>>
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Otp { get; set; } = null!;
    }
}
