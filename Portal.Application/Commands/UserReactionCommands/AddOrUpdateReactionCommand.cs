using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.UserReactionCommands
{
    public record AddOrUpdateReactionCommand : IRequest<AddOrUpdateReactionResult>
    {
        public Guid ContentId { get; init; }
        public Guid ProfileId { get; init; }
        public Guid EmotionId { get; init; }
    }

    public record AddOrUpdateReactionResult(Guid ReactionId, string Message, bool IsNew);
}
