using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.ResetPassword;

public record ResetPasswordCommand(
    string Email,
    string Token,
    string NewPassword,
    string ConfirmPassword) : IRequest<ApiResponse<ResetPasswordResponseDto>>;
