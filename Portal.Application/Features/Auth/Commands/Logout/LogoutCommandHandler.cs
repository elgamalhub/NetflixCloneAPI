using Application.Common.Interfaces;
using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.Logout
{
    public class LogoutCommandHandler
    : IRequestHandler<LogoutCommand, ApiResponse<object>>
    {
        private readonly IAuthService _authService;

        public LogoutCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }
        public async Task<ApiResponse<object>> Handle(
            LogoutCommand request,
            CancellationToken cancellationToken)
        {
            return await _authService.LogoutAsync(request.Token, cancellationToken);
        }
    }
}
