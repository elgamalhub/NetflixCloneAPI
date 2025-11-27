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

namespace Portal.Application.Features.Auth.Commands.LoginWithOTP
{
    public class LoginWithOtpCommandHandler
    : IRequestHandler<LoginWithOtpCommand, ApiResponse<LoginResponseDto>>
    {
        private readonly IAuthService _authService;
        private readonly INotificationService _notificationService;

        public LoginWithOtpCommandHandler(
   IAuthService authService,
 INotificationService notificationService)
 {
 _authService = authService;
     _notificationService = notificationService;
    }

        public async Task<ApiResponse<LoginResponseDto>> Handle(
            LoginWithOtpCommand request,
  CancellationToken cancellationToken)
        {
            var result = await _authService.LoginWithOtpAsync(
      request.Email,
                request.OtpCode,
        request.IpAddress,
  request.UserAgent,
         cancellationToken);

         // Send notification to admins on successful login
   if (result.IsSuccess)
 {
     try
    {
      var loginTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
var message = $"User '{request.Email}' logged in successfully with OTP at {loginTime}";
          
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
