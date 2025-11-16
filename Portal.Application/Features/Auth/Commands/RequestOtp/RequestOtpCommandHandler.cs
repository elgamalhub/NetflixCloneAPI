using Application.Common.Interfaces;
using Domain.Events;
using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.RequestOtp
{
    public class RequestOtpCommandHandler : IRequestHandler<RequestOtpCommand, ApiResponse<string>>
    {
        private readonly IAuthService _authService;

        public RequestOtpCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<string>> Handle(
            RequestOtpCommand request,
            CancellationToken cancellationToken)
        {
            return await _authService.RequestOtpAsync(request.Email, cancellationToken);
        }

        //private string GenerateOtp()
        //{
        //    var random = new Random();
        //    return random.Next(100000, 999999).ToString();
        //}
    }
}