using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.UserListComands
{
    public record AddContentToListCommand : IRequest<AddContentToListResult>
    {
        public Guid ListId { get; init; }
        public Guid UserId { get; init; }
        public Guid ContentId { get; init; }
        public string? Notes { get; init; }
    }

    public record AddContentToListResult(Guid ItemId, string Message);
}
