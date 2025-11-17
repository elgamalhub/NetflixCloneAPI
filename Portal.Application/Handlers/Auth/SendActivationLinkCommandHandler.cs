//using MediatR;
//using Portal.Application.Commands.Auth;
//using Portal.Application.DTOs.Auth;
//using Portal.Application.Interfaces;
//using Portal.Shared.DTOs;
//using System.Threading;
//using System.Threading.Tasks;

//namespace Portal.Application.Handlers.Auth
//{
// public class SendActivationLinkCommandHandler : IRequestHandler<SendActivationLinkCommand, ApiResponse<string>>
// {
// private readonly IAuthService _authService;
// public SendActivationLinkCommandHandler(IAuthService authService)
// {
// _authService = authService;
// }
// public async Task<ApiResponse<string>> Handle(SendActivationLinkCommand request, CancellationToken cancellationToken)
// {
// var dto = new SendActivationLinkRequestDto { Email = request.Email };
// return await _authService.SendActivationLinkAsync(dto, cancellationToken);
// }
// }
//}