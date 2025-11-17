using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.VerifyActivation
{
    // Portal.Application/Features/Auth/Commands/VerifyActivation/VerifyActivationCommand.cs
    public record VerifyActivationCommand(string Token)
        : IRequest<ApiResponse<VerifyActivationResponseDto>>;

}
