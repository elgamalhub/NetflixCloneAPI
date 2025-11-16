//using MediatR;
//using Portal.Application.Commands.Auth;
//using Portal.Application.DTOs.Auth;
//using Portal.Application.Interfaces;
//using Portal.Shared.DTOs;

//namespace Portal.Application.Handlers.Auth
//{
//    public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, ApiResponse<VerifyOtpResponseDto>>
//    {
//   private readonly IAuthService _authService;

//        public VerifyOtpCommandHandler(IAuthService authService)
//        {
//       _authService = authService;
//      }

//        public async Task<ApiResponse<VerifyOtpResponseDto>> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
//        {
//         var verifyDto = new VerifyOtpRequestDto
//      {
//  Email = request.Email,
//                Password = request.Password,
//Otp = request.Otp
//         };

//    return await _authService.VerifyOtpAsync(verifyDto, cancellationToken);
//        }
//    }
//}
