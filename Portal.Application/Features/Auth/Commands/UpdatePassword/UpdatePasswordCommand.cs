using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;

namespace Portal.Application.Features.Auth.Commands.UpdatePassword;

public record UpdatePasswordCommand(Guid UserId,string CurrentPassword, string NewPassword)
    : IRequest<ApiResponse<UpdatePasswordResponseDto>>;