using Application.Common.Interfaces;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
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
        private readonly INotificationService _notificationService;

        public LoginWithPasswordCommandHandler(
            IAuthService authService,
            INotificationService notificationService)
        {
            _authService = authService;
            _notificationService = notificationService;
        }

        public async Task<ApiResponse<LoginResponseDto>> Handle(
            LoginWithPasswordCommand request,
            CancellationToken cancellationToken)
        {
            // Pass IsAdminLogin to the service for admin login logic
            var result = await _authService.LoginWithPasswordAsync(
                request.Email,
                request.Password,
                request.IpAddress,
                request.UserAgent,
                cancellationToken,
                request.IsAdminLogin // new flag
            );

            // Send notification to admins on successful login (skip for admin logins)
            if (result.IsSuccess && !request.IsAdminLogin)
            {
                try
                {
                    var loginTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
                    var message = $"User '{request.Email}' logged in successfully at {loginTime}";

                    if (!string.IsNullOrEmpty(request.IpAddress))
                    {
                        message += $" from IP: {request.IpAddress}";
                    }

                    await _notificationService.SendToAdminsAsync(message, cancellationToken);
                }
                catch (Exception ex)
                {
                    // Log but don't fail the login if notification fails
                    Console.WriteLine($"Failed to send admin notification: {ex.Message}");
                }
            }

            return result;
        }
    }
}
