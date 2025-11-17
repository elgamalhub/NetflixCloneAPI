using Application.Common.Interfaces;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.ResendActivation
{
    public class ResendActivationCommandHandler
    : IRequestHandler<ResendActivationCommand, ApiResponse<RegisterResponseDto>>
    {
        private readonly IAuthService _authService;

        public ResendActivationCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<RegisterResponseDto>> Handle(
            ResendActivationCommand request,
            CancellationToken cancellationToken)
        {
            return await _authService.ResendActivationLinkAsync(request.Email, cancellationToken);
        }
    }

}
