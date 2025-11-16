using Application.Common.Interfaces;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.SetPassword
{
    public class SetPasswordCommandHandler : IRequestHandler<SetPasswordCommand, ApiResponse<SetPasswordResponseDto>>
    {
        private readonly IAuthService _authService;

        public SetPasswordCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<SetPasswordResponseDto>> Handle(
            SetPasswordCommand request,
            CancellationToken cancellationToken)
        {
            return await _authService.SetPasswordAsync(
                request.Token,
                request.Password,
                request.ConfirmPassword,
                cancellationToken);
        }
    }
}
