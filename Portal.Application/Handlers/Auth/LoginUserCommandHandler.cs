//using Application.Common.Interfaces;
//using MediatR;
//using Portal.Application.Commands.Auth;
//using Portal.Application.DTOs.Auth;
//using Portal.Application.Interfaces;
//using Portal.Shared.DTOs;

//namespace Portal.Application.Handlers.Auth
//{
//    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, ApiResponse<LoginResponseDto>>
//    {
//        private readonly IAuthService _authService;

//        public LoginUserCommandHandler(IAuthService authService)
//   {
//      _authService = authService;
//        }

//        public async Task<ApiResponse<LoginResponseDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
//     {
//            var loginDto = new LoginRequestDto
//        {
//     Email = request.Email,
//                Password = request.Password
//     };

//     return await _authService.LoginAsync(loginDto, cancellationToken);
//        }
//    }
//}
