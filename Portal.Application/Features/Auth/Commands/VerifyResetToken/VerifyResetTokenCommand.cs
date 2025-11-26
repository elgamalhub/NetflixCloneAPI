using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.VerifyResetToken;

public record VerifyResetTokenCommand(string Token) : IRequest<ApiResponse<VerifyResetTokenResponseDto>>;
