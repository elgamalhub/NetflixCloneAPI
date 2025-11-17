using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.RevokeSession
{
    public class RevokeSessionCommand : IRequest<ApiResponse<object>>
    {
        public Guid SessionId { get; set; }
        public Guid UserId { get; set; } // Current authenticated user
    }
}
