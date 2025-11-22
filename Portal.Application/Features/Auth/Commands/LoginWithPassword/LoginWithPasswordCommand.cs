using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.LoginWithPassword
{
    public record LoginWithPasswordCommand(
        string Email,
        string Password,
        string? IpAddress,
        string? UserAgent,
        bool IsAdminLogin = false // default false for normal login
    ) : IRequest<ApiResponse<LoginResponseDto>>;
}
