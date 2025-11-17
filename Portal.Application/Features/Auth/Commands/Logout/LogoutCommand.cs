using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.Logout
{
    public record LogoutCommand(string Token)
    : IRequest<ApiResponse<object>>;
}
