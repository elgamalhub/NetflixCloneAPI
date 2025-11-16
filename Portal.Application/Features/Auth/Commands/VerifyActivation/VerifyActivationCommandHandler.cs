using Application.Common.Interfaces;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.VerifyActivation
{
    public class VerifyActivationCommandHandler : IRequestHandler<VerifyActivationCommand, ApiResponse<VerifyActivationResponseDto>>
    {
        private readonly IAuthService _authService;

        public VerifyActivationCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<VerifyActivationResponseDto>> Handle(
            VerifyActivationCommand request,
            CancellationToken cancellationToken)
        {
            return await _authService.VerifyActivationTokenAsync(request.Token, cancellationToken);
        }
    }
}
