//using MediatR;
//using Portal.Application.Commands.Auth;
//using Portal.Application.DTOs.Auth;
//using Portal.Application.Interfaces;
//using Portal.Shared.DTOs;

//namespace Portal.Application.Handlers.Auth
//{
//    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, ApiResponse<RegisterResponseDto>>
// {
//     private readonly IAuthService _authService;

//  public RegisterUserCommandHandler(IAuthService authService)
//      {
//         _authService = authService;
//     }

//        public async Task<ApiResponse<RegisterResponseDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
//        {
//            var registerDto = new RegisterRequestDto
//            {
//     FullName = request.FullName,
//       Email = request.Email,
//        Password = request.Password,
//            ConfirmPassword = request.ConfirmPassword,
//        Role = request.Role,
//         PhoneNumber = request.PhoneNumber ?? string.Empty,
//             Address = request.Address ?? string.Empty
//        };

//     return await _authService.RegisterAsync(registerDto, cancellationToken);
//   }
//    }
//}
