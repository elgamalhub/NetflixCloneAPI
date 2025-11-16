using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.UserListComands
{
    public record DeleteUserListCommand : IRequest<DeleteUserListResult>
    {
        public Guid ListId { get; init; }
        public Guid UserId { get; init; }
    }
    public record DeleteUserListResult(bool Success, string Message);
}
