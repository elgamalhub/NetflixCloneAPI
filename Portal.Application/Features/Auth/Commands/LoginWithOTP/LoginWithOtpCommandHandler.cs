using Application.Common.Interfaces;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.LoginWithOTP
{
    public class LoginWithOtpCommandHandler
    : IRequestHandler<LoginWithOtpCommand, ApiResponse<LoginResponseDto>>
    {
        private readonly IAuthService _authService;

        public LoginWithOtpCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<LoginResponseDto>> Handle(
            LoginWithOtpCommand request,
            CancellationToken cancellationToken)
        {
            return await _authService.LoginWithOtpAsync(
                request.Email,
                request.OtpCode,
                request.IpAddress,
                request.UserAgent,
                cancellationToken);
        }
    }
}
