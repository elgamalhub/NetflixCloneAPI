using Application.Common.Interfaces;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.LoginWithPassword
{
    public class LoginWithPasswordCommandHandler
    : IRequestHandler<LoginWithPasswordCommand, ApiResponse<LoginResponseDto>>
    {
        private readonly IAuthService _authService;

        public LoginWithPasswordCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<LoginResponseDto>> Handle(
            LoginWithPasswordCommand request,
            CancellationToken cancellationToken)
        {
            // Pass IsAdminLogin to the service for admin login logic
            return await _authService.LoginWithPasswordAsync(
                request.Email,
                request.Password,
                request.IpAddress,
                request.UserAgent,
                cancellationToken,
                request.IsAdminLogin // new flag
            );
        }
    }
}
