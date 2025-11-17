using Application.Common.Interfaces;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.Register
{
    public class RegisterUserCommandHandler(IAuthService _authService)
    : IRequestHandler<RegisterUserCommand, ApiResponse<RegisterResponseDto>>
    {
        public async Task<ApiResponse<RegisterResponseDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
            => await _authService.CreateUserAndActivationTokenAsync(request.Email, cancellationToken);
    }
}
