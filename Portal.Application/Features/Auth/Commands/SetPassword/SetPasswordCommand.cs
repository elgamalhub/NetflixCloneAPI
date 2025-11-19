using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.SetPassword
{
    public record SetPasswordCommand(string Email, string Password, string ConfirmPassword)
        : IRequest<ApiResponse<SetPasswordResponseDto>>;
}
