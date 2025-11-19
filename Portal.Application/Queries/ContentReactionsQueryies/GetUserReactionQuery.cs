using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.ContentReactionsQueryies
{
    public record GetUserReactionQuery : IRequest<UserReactionDto?>
    {
        public Guid ContentId { get; init; }
        public Guid ProfileId { get; init; }
    }

    public record UserReactionDto
    {
        public Guid ReactionId { get; init; }
        public Guid EmotionId { get; init; }
        public string EmotionNameEn { get; init; } = string.Empty;
        public string EmotionNameAr { get; init; } = string.Empty;
        public string Icon { get; init; } = string.Empty;
        public DateTime ReactedAt { get; init; }
    }
}
