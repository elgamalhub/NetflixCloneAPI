using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.Tokens.RevokeAllUserTokens
{
    public record RevokeAllUserTokensCommand(Guid UserId) : IRequest<ApiResponse<object>>;
}
