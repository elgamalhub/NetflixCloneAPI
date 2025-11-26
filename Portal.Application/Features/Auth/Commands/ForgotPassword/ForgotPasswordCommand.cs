using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<ApiResponse<ForgotPasswordResponseDto>>;
