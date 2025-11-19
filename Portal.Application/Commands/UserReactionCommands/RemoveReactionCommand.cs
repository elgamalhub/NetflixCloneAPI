using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.UserReactionCommands
{
    public record RemoveReactionCommand : IRequest<RemoveReactionResult>
    {
        public Guid ContentId { get; init; }
        public Guid ProfileId { get; init; }
    }

    public record RemoveReactionResult(bool Success, string Message);
}
