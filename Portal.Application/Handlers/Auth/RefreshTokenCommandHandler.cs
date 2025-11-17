//using MediatR;
//using Portal.Application.Commands.Auth;
//using Portal.Application.DTOs.Auth;
//using Portal.Application.Interfaces;
//using Portal.Shared.DTOs;

//namespace Portal.Application.Handlers.Auth
//{
//    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ApiResponse<VerifyOtpResponseDto>>
//    {
//   private readonly IAuthService _authService;

//        public RefreshTokenCommandHandler(IAuthService authService)
//        {
//        _authService = authService;
//        }

//     public async Task<ApiResponse<VerifyOtpResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
//   {
//    var refreshDto = new RefreshTokenRequestDto
//            {
//     RefreshToken = request.RefreshToken
//      };

//  return await _authService.RefreshTokenAsync(refreshDto, cancellationToken);
//     }
//    }
//}
