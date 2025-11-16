using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.UserListComands
{
    public record RemoveContentFromListCommand : IRequest<RemoveContentFromListResult>
    {
        public Guid ListId { get; init; }
        public Guid UserId { get; init; }
        public Guid ContentId { get; init; }
    }

    public record RemoveContentFromListResult(bool Success, string Message);
}
